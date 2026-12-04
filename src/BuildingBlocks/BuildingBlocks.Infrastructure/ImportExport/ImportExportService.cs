using System.Text;
using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Storage;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Integrations;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.ImportExport;

public class ImportExportService : IImportExportService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<ImportExportService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public ImportExportService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IFileStorageService fileStorageService,
        ILogger<ImportExportService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    public async Task<Result<ImportPreviewDto>> UploadAndValidateImportAsync(
        string entityType,
        string conflictPolicy,
        string fileName,
        Stream fileStream,
        CancellationToken ct = default)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (ext != ".csv" && ext != ".txt")
        {
            return Result.Failure<ImportPreviewDto>(
                Error.Validation("Import.InvalidFormat", "Only CSV files are currently supported for bulk import."));
        }

        // Save file in memory buffer so we can store it and parse it
        using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream, ct);
        memoryStream.Position = 0;

        if (memoryStream.Length == 0)
        {
            return Result.Failure<ImportPreviewDto>(
                Error.Validation("Import.EmptyFile", "The uploaded import file is empty."));
        }

        // 1. Store the uploaded file in tenant private storage
        var storedResult = await _fileStorageService.SaveFileAsync(
            CurrentTenantId,
            "imports",
            fileName,
            "text/csv",
            memoryStream,
            ct);

        memoryStream.Position = 0;
        var parsedRows = CsvHelperUtility.ParseCsv(memoryStream);

        if (parsedRows.Count < 2)
        {
            return Result.Failure<ImportPreviewDto>(
                Error.Validation("Import.InsufficientRows", "Import file must contain at least a header row and one data row."));
        }

        var headers = parsedRows[0].Select(h => h.Trim()).ToList();
        var dataRows = parsedRows.Skip(1).ToList();

        var importJob = new ImportJob(Guid.NewGuid(), CurrentTenantId)
        {
            EntityType = entityType,
            OriginalFileName = fileName,
            StorageKey = storedResult.StorageKey,
            FileSizeBytes = storedResult.FileSizeBytes,
            FileFormat = "CSV",
            Status = "Validating",
            ConflictPolicy = conflictPolicy,
            TotalRows = dataRows.Count,
            CreatedByUserId = _currentUser.UserId,
            CreatedAtUtc = DateTime.UtcNow
        };

        var errors = new List<ImportRowError>();
        var sampleRows = new List<Dictionary<string, string>>();

        // Validate mandatory headers based on entity type
        var normalizedEntityType = entityType.Trim().ToLowerInvariant();
        var headerError = ValidateHeaders(normalizedEntityType, headers);
        if (!string.IsNullOrEmpty(headerError))
        {
            importJob.Status = "Failed";
            importJob.FailureReason = headerError;
            _dbContext.ImportJobs.Add(importJob);
            await _dbContext.SaveChangesAsync(ct);

            return Result.Failure<ImportPreviewDto>(Error.Validation("Import.MissingHeaders", headerError));
        }

        // Validate individual data rows
        var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int validCount = 0;
        int invalidCount = 0;

        for (int i = 0; i < dataRows.Count; i++)
        {
            int rowNum = i + 2; // Row 1 is header, so data starts at row 2
            var row = dataRows[i];
            var rowDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            for (int h = 0; h < headers.Count; h++)
            {
                var val = h < row.Count ? row[h] : string.Empty;
                rowDict[headers[h]] = val;
            }

            if (i < 5)
            {
                sampleRows.Add(rowDict);
            }

            var rowErrors = await ValidateRowAsync(normalizedEntityType, rowNum, rowDict, seenKeys, conflictPolicy, ct);

            if (rowErrors.Any(e => e.Severity == "Error"))
            {
                invalidCount++;
                errors.AddRange(rowErrors);
            }
            else
            {
                validCount++;
                errors.AddRange(rowErrors.Where(e => e.Severity == "Warning"));
            }
        }

        importJob.ValidRows = validCount;
        importJob.InvalidRows = invalidCount;
        importJob.Status = invalidCount == dataRows.Count ? "Failed" : "Validated";
        if (invalidCount == dataRows.Count)
        {
            importJob.FailureReason = "All rows failed validation.";
        }

        _dbContext.ImportJobs.Add(importJob);

        foreach (var err in errors)
        {
            err.ImportJobId = importJob.Id;
            _dbContext.ImportRowErrors.Add(err);
        }

        await _dbContext.SaveChangesAsync(ct);

        var preview = new ImportPreviewDto
        {
            ImportJobId = importJob.Id,
            EntityType = entityType,
            OriginalFileName = fileName,
            Status = importJob.Status,
            ConflictPolicy = conflictPolicy,
            TotalRows = dataRows.Count,
            ValidRows = validCount,
            InvalidRows = invalidCount,
            SampleRows = sampleRows,
            Errors = errors.Take(50).Select(e => new ImportRowErrorDto
            {
                Id = e.Id,
                RowNumber = e.RowNumber,
                FieldName = e.FieldName,
                RawValue = e.RawValue,
                ErrorMessage = e.ErrorMessage,
                Severity = e.Severity
            }).ToList()
        };

        return Result.Success(preview);
    }

    private string? ValidateHeaders(string entityType, List<string> headers)
    {
        var hSet = new HashSet<string>(headers, StringComparer.OrdinalIgnoreCase);

        return entityType switch
        {
            "books" when !hSet.Contains("Title") || !hSet.Contains("ISBN") =>
                "CSV must contain 'Title' and 'ISBN' columns for Books import.",
            "members" when !hSet.Contains("FirstName") || !hSet.Contains("LastName") || !hSet.Contains("Email") =>
                "CSV must contain 'FirstName', 'LastName', and 'Email' columns for Members import.",
            "copies" when !hSet.Contains("Barcode") =>
                "CSV must contain 'Barcode' column for Copies import.",
            _ => null
        };
    }

    private async Task<List<ImportRowError>> ValidateRowAsync(
        string entityType,
        int rowNumber,
        Dictionary<string, string> rowDict,
        HashSet<string> seenKeys,
        string conflictPolicy,
        CancellationToken ct)
    {
        var errors = new List<ImportRowError>();

        switch (entityType)
        {
            case "books":
                rowDict.TryGetValue("Title", out var title);
                rowDict.TryGetValue("ISBN", out var isbn);

                if (string.IsNullOrWhiteSpace(title))
                {
                    errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                    {
                        RowNumber = rowNumber,
                        FieldName = "Title",
                        ErrorMessage = "Book title cannot be blank.",
                        Severity = "Error"
                    });
                }

                if (string.IsNullOrWhiteSpace(isbn))
                {
                    errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                    {
                        RowNumber = rowNumber,
                        FieldName = "ISBN",
                        ErrorMessage = "ISBN is required.",
                        Severity = "Error"
                    });
                }
                else
                {
                    var cleanIsbn = isbn.Replace("-", "").Trim();
                    if (seenKeys.Contains(cleanIsbn))
                    {
                        errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                        {
                            RowNumber = rowNumber,
                            FieldName = "ISBN",
                            RawValue = isbn,
                            ErrorMessage = $"Duplicate ISBN '{isbn}' found within the import file.",
                            Severity = conflictPolicy == "RejectOnDuplicate" ? "Error" : "Warning"
                        });
                    }
                    else
                    {
                        seenKeys.Add(cleanIsbn);
                        var existsInDb = await _dbContext.Books
                            .AnyAsync(b => b.TenantId == CurrentTenantId && (b.ISBN13 == cleanIsbn || b.ISBN10 == cleanIsbn), ct);

                        if (existsInDb)
                        {
                            errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                            {
                                RowNumber = rowNumber,
                                FieldName = "ISBN",
                                RawValue = isbn,
                                ErrorMessage = $"Book with ISBN '{isbn}' already exists in catalog.",
                                Severity = conflictPolicy == "RejectOnDuplicate" ? "Error" : "Warning"
                            });
                        }
                    }
                }
                break;

            case "members":
                rowDict.TryGetValue("FirstName", out var fn);
                rowDict.TryGetValue("LastName", out var ln);
                rowDict.TryGetValue("Email", out var email);

                if (string.IsNullOrWhiteSpace(fn))
                {
                    errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                    {
                        RowNumber = rowNumber,
                        FieldName = "FirstName",
                        ErrorMessage = "First name is required.",
                        Severity = "Error"
                    });
                }

                if (string.IsNullOrWhiteSpace(ln))
                {
                    errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                    {
                        RowNumber = rowNumber,
                        FieldName = "LastName",
                        ErrorMessage = "Last name is required.",
                        Severity = "Error"
                    });
                }

                if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                {
                    errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                    {
                        RowNumber = rowNumber,
                        FieldName = "Email",
                        RawValue = email,
                        ErrorMessage = "A valid email address is required.",
                        Severity = "Error"
                    });
                }
                else
                {
                    var cleanEmail = email.Trim().ToLowerInvariant();
                    if (seenKeys.Contains(cleanEmail))
                    {
                        errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                        {
                            RowNumber = rowNumber,
                            FieldName = "Email",
                            RawValue = email,
                            ErrorMessage = $"Duplicate email '{email}' within import file.",
                            Severity = conflictPolicy == "RejectOnDuplicate" ? "Error" : "Warning"
                        });
                    }
                    else
                    {
                        seenKeys.Add(cleanEmail);
                        var existsInDb = await _dbContext.Members
                            .AnyAsync(m => m.TenantId == CurrentTenantId && m.Email == cleanEmail, ct);

                        if (existsInDb)
                        {
                            errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                            {
                                RowNumber = rowNumber,
                                FieldName = "Email",
                                RawValue = email,
                                ErrorMessage = $"Member with email '{email}' already exists.",
                                Severity = conflictPolicy == "RejectOnDuplicate" ? "Error" : "Warning"
                            });
                        }
                    }
                }
                break;

            case "copies":
                rowDict.TryGetValue("Barcode", out var barcode);
                if (string.IsNullOrWhiteSpace(barcode))
                {
                    errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                    {
                        RowNumber = rowNumber,
                        FieldName = "Barcode",
                        ErrorMessage = "Barcode is required.",
                        Severity = "Error"
                    });
                }
                else
                {
                    var cleanBarcode = barcode.Trim();
                    if (seenKeys.Contains(cleanBarcode))
                    {
                        errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                        {
                            RowNumber = rowNumber,
                            FieldName = "Barcode",
                            RawValue = barcode,
                            ErrorMessage = $"Duplicate barcode '{barcode}' within import file.",
                            Severity = conflictPolicy == "RejectOnDuplicate" ? "Error" : "Warning"
                        });
                    }
                    else
                    {
                        seenKeys.Add(cleanBarcode);
                        var existsInDb = await _dbContext.BookCopies
                            .AnyAsync(c => c.TenantId == CurrentTenantId && c.Barcode == cleanBarcode, ct);

                        if (existsInDb)
                        {
                            errors.Add(new ImportRowError(Guid.NewGuid(), CurrentTenantId)
                            {
                                RowNumber = rowNumber,
                                FieldName = "Barcode",
                                RawValue = barcode,
                                ErrorMessage = $"Copy with barcode '{barcode}' already exists.",
                                Severity = conflictPolicy == "RejectOnDuplicate" ? "Error" : "Warning"
                            });
                        }
                    }
                }
                break;
        }

        return errors;
    }

    public async Task<Result<ImportJobDto>> ConfirmImportAsync(Guid importJobId, CancellationToken ct = default)
    {
        var job = await _dbContext.ImportJobs
            .Include(j => j.Errors)
            .FirstOrDefaultAsync(j => j.Id == importJobId && j.TenantId == CurrentTenantId, ct);

        if (job == null)
        {
            return Result.Failure<ImportJobDto>(Error.NotFound("Import.NotFound", $"Import job '{importJobId}' not found."));
        }

        if (job.Status != "Validated")
        {
            return Result.Failure<ImportJobDto>(
                Error.Validation("Import.InvalidState", $"Cannot confirm import job in '{job.Status}' state. Must be 'Validated'."));
        }

        if (job.ConflictPolicy == "RejectOnDuplicate" && job.InvalidRows > 0)
        {
            return Result.Failure<ImportJobDto>(
                Error.Conflict("Import.ErrorsPresent", "Cannot confirm import when conflict policy is 'RejectOnDuplicate' and errors exist."));
        }

        job.Status = "Processing";
        job.StartedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        // Retrieve the stored file
        var fileStreamResult = await _fileStorageService.GetFileAsync(job.StorageKey, ct);
        if (fileStreamResult == null)
        {
            job.Status = "Failed";
            job.FailureReason = "Stored import file was not found in storage.";
            await _dbContext.SaveChangesAsync(ct);
            return Result.Failure<ImportJobDto>(Error.NotFound("Import.FileNotFound", job.FailureReason));
        }

        await using (fileStreamResult)
        {
            var parsedRows = CsvHelperUtility.ParseCsv(fileStreamResult.Stream);
            var headers = parsedRows[0].Select(h => h.Trim()).ToList();
            var dataRows = parsedRows.Skip(1).ToList();

            int successful = 0;
            int failed = 0;
            var errorRowNums = job.Errors.Where(e => e.Severity == "Error").Select(e => e.RowNumber).ToHashSet();

            for (int i = 0; i < dataRows.Count; i++)
            {
                int rowNum = i + 2;
                if (errorRowNums.Contains(rowNum))
                {
                    failed++;
                    continue;
                }

                var row = dataRows[i];
                var rowDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int h = 0; h < headers.Count; h++)
                {
                    rowDict[headers[h]] = h < row.Count ? row[h] : string.Empty;
                }

                try
                {
                    await ProcessImportRowAsync(job.EntityType.ToLowerInvariant(), rowDict, job.ConflictPolicy, ct);
                    successful++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to import row {RowNum} for job {JobId}", rowNum, job.Id);
                    failed++;
                }
            }

            job.ProcessedRows = dataRows.Count;
            job.SuccessfulRows = successful;
            job.FailedRows = failed;
            job.CompletedAtUtc = DateTime.UtcNow;
            job.Status = failed > 0 ? "CompletedWithErrors" : "Completed";

            await _dbContext.SaveChangesAsync(ct);
        }

        return Result.Success(MapToDto(job));
    }

    private async Task ProcessImportRowAsync(string entityType, Dictionary<string, string> rowDict, string conflictPolicy, CancellationToken ct)
    {
        switch (entityType)
        {
            case "books":
                rowDict.TryGetValue("Title", out var title);
                rowDict.TryGetValue("ISBN", out var isbn);
                rowDict.TryGetValue("Description", out var desc);
                rowDict.TryGetValue("Language", out var lang);
                rowDict.TryGetValue("Year", out var yearStr);

                var cleanIsbn = (isbn ?? string.Empty).Replace("-", "").Trim();
                int.TryParse(yearStr, out var year);
                if (year <= 0) year = DateTime.UtcNow.Year;

                var existingBook = await _dbContext.Books
                    .FirstOrDefaultAsync(b => b.TenantId == CurrentTenantId && (b.ISBN13 == cleanIsbn || b.ISBN10 == cleanIsbn), ct);

                if (existingBook != null)
                {
                    if (conflictPolicy == "UpdateExisting")
                    {
                        existingBook.Title = title ?? existingBook.Title;
                        existingBook.Description = desc ?? existingBook.Description;
                        existingBook.Language = string.IsNullOrWhiteSpace(lang) ? existingBook.Language : lang;
                        existingBook.PublicationYear = year > 0 ? year : existingBook.PublicationYear;
                    }
                    // Else SkipDuplicates
                }
                else
                {
                    var newBook = new Book(Guid.NewGuid(), CurrentTenantId)
                    {
                        Title = title ?? "Untitled Book",
                        ISBN13 = cleanIsbn,
                        Description = desc,
                        Language = string.IsNullOrWhiteSpace(lang) ? "English" : lang,
                        PublicationYear = year,
                        Status = "Available"
                    };
                    _dbContext.Books.Add(newBook);
                }
                break;

            case "members":
                rowDict.TryGetValue("FirstName", out var fn);
                rowDict.TryGetValue("LastName", out var ln);
                rowDict.TryGetValue("Email", out var email);
                rowDict.TryGetValue("Phone", out var phone);

                var cleanEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
                var existingMember = await _dbContext.Members
                    .FirstOrDefaultAsync(m => m.TenantId == CurrentTenantId && m.Email == cleanEmail, ct);

                if (existingMember != null)
                {
                    if (conflictPolicy == "UpdateExisting")
                    {
                        existingMember.FirstName = fn ?? existingMember.FirstName;
                        existingMember.LastName = ln ?? existingMember.LastName;
                        existingMember.PhoneNumber = phone ?? existingMember.PhoneNumber;
                    }
                }
                else
                {
                    var newMember = new Member(Guid.NewGuid(), CurrentTenantId)
                    {
                        FirstName = fn ?? "Member",
                        LastName = ln ?? "User",
                        Email = cleanEmail,
                        PhoneNumber = phone,
                        MembershipNumber = $"MEM-{Guid.NewGuid():N}"[..10],
                        Status = "Active",
                        MembershipStartDate = DateTime.UtcNow,
                        MembershipExpiryDate = DateTime.UtcNow.AddYears(1)
                    };
                    _dbContext.Members.Add(newMember);
                }
                break;

            case "copies":
                rowDict.TryGetValue("Barcode", out var barcode);
                rowDict.TryGetValue("AccessionNumber", out var acc);

                var cleanBarcode = (barcode ?? string.Empty).Trim();
                var existingCopy = await _dbContext.BookCopies
                    .FirstOrDefaultAsync(c => c.TenantId == CurrentTenantId && c.Barcode == cleanBarcode, ct);

                if (existingCopy != null)
                {
                    if (conflictPolicy == "UpdateExisting")
                    {
                        existingCopy.AccessionNumber = acc ?? existingCopy.AccessionNumber;
                    }
                }
                else
                {
                    var firstBook = await _dbContext.Books
                        .Where(b => b.TenantId == CurrentTenantId)
                        .Select(b => b.Id)
                        .FirstOrDefaultAsync(ct);

                    var firstBranch = await _dbContext.Branches
                        .Where(b => b.TenantId == CurrentTenantId)
                        .Select(b => b.Id)
                        .FirstOrDefaultAsync(ct);

                    var newCopy = new BookCopy(Guid.NewGuid(), CurrentTenantId)
                    {
                        BookId = firstBook,
                        BranchId = firstBranch,
                        Barcode = cleanBarcode,
                        AccessionNumber = string.IsNullOrWhiteSpace(acc) ? $"ACC-{cleanBarcode}" : acc,
                        Status = "Available",
                        Condition = "Good"
                    };
                    _dbContext.BookCopies.Add(newCopy);
                }
                break;
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<Result<bool>> CancelImportAsync(Guid importJobId, CancellationToken ct = default)
    {
        var job = await _dbContext.ImportJobs
            .FirstOrDefaultAsync(j => j.Id == importJobId && j.TenantId == CurrentTenantId, ct);

        if (job == null)
        {
            return Result.Failure<bool>(Error.NotFound("Import.NotFound", "Import job not found."));
        }

        job.Status = "Cancelled";
        await _dbContext.SaveChangesAsync(ct);

        try
        {
            await _fileStorageService.DeleteFileAsync(job.StorageKey, ct);
        }
        catch { }

        return Result.Success(true);
    }

    public async Task<Result<ImportJobDto>> GetImportJobByIdAsync(Guid importJobId, CancellationToken ct = default)
    {
        var job = await _dbContext.ImportJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == importJobId && j.TenantId == CurrentTenantId, ct);

        if (job == null)
        {
            return Result.Failure<ImportJobDto>(Error.NotFound("Import.NotFound", "Import job not found."));
        }

        return Result.Success(MapToDto(job));
    }

    public async Task<Result<PagedList<ImportJobDto>>> GetImportJobsAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.ImportJobs
            .AsNoTracking()
            .Where(j => j.TenantId == CurrentTenantId)
            .OrderByDescending(j => j.CreatedAtUtc);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(j => MapToDto(j))
            .ToListAsync(ct);

        return Result.Success(new PagedList<ImportJobDto>(items, total, pageNumber, pageSize));
    }

    public async Task<Result<List<ImportRowErrorDto>>> GetImportErrorsAsync(Guid importJobId, CancellationToken ct = default)
    {
        var errors = await _dbContext.ImportRowErrors
            .AsNoTracking()
            .Where(e => e.ImportJobId == importJobId && e.TenantId == CurrentTenantId)
            .OrderBy(e => e.RowNumber)
            .Select(e => new ImportRowErrorDto
            {
                Id = e.Id,
                RowNumber = e.RowNumber,
                FieldName = e.FieldName,
                RawValue = e.RawValue,
                ErrorMessage = e.ErrorMessage,
                Severity = e.Severity
            })
            .ToListAsync(ct);

        return Result.Success(errors);
    }

    // --- Export Implementation ---

    public async Task<Result<ExportJobDto>> CreateExportJobAsync(CreateExportRequest request, CancellationToken ct = default)
    {
        var entityType = (request.EntityType ?? "Books").Trim();
        var format = (request.FileFormat ?? "CSV").Trim().ToUpperInvariant();

        // Security / permission check for sensitive entities
        if (entityType.Equals("Members", StringComparison.OrdinalIgnoreCase))
        {
            if (!_currentUser.Permissions.Contains(Permissions.Members.View) &&
                !string.Equals(_currentUser.Role, "SystemAdmin", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(_currentUser.Role, "LibraryAdmin", StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure<ExportJobDto>(
                    Error.Unauthorized("Export.Unauthorized", "You do not have permission to export member data."));
            }
        }
        else if (entityType.Equals("Fines", StringComparison.OrdinalIgnoreCase))
        {
            if (!_currentUser.Permissions.Contains(Permissions.Finance.View))
            {
                return Result.Failure<ExportJobDto>(
                    Error.Unauthorized("Export.Unauthorized", "You do not have permission to export financial data."));
            }
        }

        var exportJob = new ExportJob(Guid.NewGuid(), CurrentTenantId)
        {
            EntityType = entityType,
            FileFormat = format,
            Status = "Processing",
            FilterCriteriaJson = request.FilterCriteriaJson,
            FileName = $"{entityType.ToLower()}_export_{DateTime.UtcNow:yyyyMMddHHmmss}.csv",
            CreatedByUserId = _currentUser.UserId,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddHours(24)
        };

        // Generate data rows
        var (headers, rows, count) = await QueryExportDataAsync(entityType, ct);

        // Apply formula injection protection and generate CSV bytes
        var csvBytes = CsvHelperUtility.WriteCsv(headers, rows);

        // Save export file to private tenant storage
        using var stream = new MemoryStream(csvBytes);
        var stored = await _fileStorageService.SaveFileAsync(
            CurrentTenantId,
            "exports",
            exportJob.FileName,
            "text/csv",
            stream,
            ct);

        exportJob.StorageKey = stored.StorageKey;
        exportJob.FileSizeBytes = stored.FileSizeBytes;
        exportJob.TotalRecords = count;
        exportJob.Status = "Completed";
        exportJob.CompletedAtUtc = DateTime.UtcNow;

        _dbContext.ExportJobs.Add(exportJob);
        await _dbContext.SaveChangesAsync(ct);

        return Result.Success(MapExportToDto(exportJob));
    }

    private async Task<(List<string> headers, List<List<string?>> rows, int count)> QueryExportDataAsync(
        string entityType,
        CancellationToken ct)
    {
        var headers = new List<string>();
        var rows = new List<List<string?>>();

        switch (entityType.ToLowerInvariant())
        {
            case "books":
                headers = new List<string> { "Id", "Title", "ISBN", "Language", "PublicationYear", "Status", "CreatedAt" };
                var books = await _dbContext.Books
                    .AsNoTracking()
                    .Where(b => b.TenantId == CurrentTenantId)
                    .OrderBy(b => b.Title)
                    .ToListAsync(ct);

                rows = books.Select(b => new List<string?>
                {
                    b.Id.ToString(),
                    b.Title,
                    b.ISBN13 ?? b.ISBN10,
                    b.Language,
                    b.PublicationYear.ToString(),
                    b.Status,
                    b.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss")
                }).ToList();
                return (headers, rows, books.Count);

            case "members":
                headers = new List<string> { "Id", "MembershipNumber", "FirstName", "LastName", "Email", "Phone", "Category", "Status", "ExpiryDate" };
                var members = await _dbContext.Members
                    .AsNoTracking()
                    .Where(m => m.TenantId == CurrentTenantId)
                    .OrderBy(m => m.LastName)
                    .ToListAsync(ct);

                rows = members.Select(m => new List<string?>
                {
                    m.Id.ToString(),
                    m.MembershipNumber,
                    m.FirstName,
                    m.LastName,
                    m.Email,
                    m.PhoneNumber,
                    m.MemberCategory,
                    m.Status,
                    m.MembershipExpiryDate.ToString("yyyy-MM-dd")
                }).ToList();
                return (headers, rows, members.Count);

            case "copies":
                headers = new List<string> { "Id", "Barcode", "AccessionNumber", "Status", "Condition" };
                var copies = await _dbContext.BookCopies
                    .AsNoTracking()
                    .Where(c => c.TenantId == CurrentTenantId)
                    .OrderBy(c => c.Barcode)
                    .ToListAsync(ct);

                rows = copies.Select(c => new List<string?>
                {
                    c.Id.ToString(),
                    c.Barcode,
                    c.AccessionNumber,
                    c.Status,
                    c.Condition
                }).ToList();
                return (headers, rows, copies.Count);

            case "events":
                headers = new List<string> { "Id", "Title", "EventType", "Category", "Venue", "StartDateTime", "Capacity", "Status" };
                var events = await _dbContext.LibraryEvents
                    .AsNoTracking()
                    .Where(e => e.TenantId == CurrentTenantId)
                    .OrderBy(e => e.StartDateTimeUtc)
                    .ToListAsync(ct);

                rows = events.Select(e => new List<string?>
                {
                    e.Id.ToString(),
                    e.Title,
                    e.EventType,
                    e.Category,
                    e.Venue,
                    e.StartDateTimeUtc.ToString("yyyy-MM-dd HH:mm"),
                    e.MaxCapacity.ToString(),
                    e.Status
                }).ToList();
                return (headers, rows, events.Count);

            default:
                headers = new List<string> { "Id", "Info" };
                return (headers, rows, 0);
        }
    }

    public async Task<Result<ExportJobDto>> GetExportJobByIdAsync(Guid exportJobId, CancellationToken ct = default)
    {
        var job = await _dbContext.ExportJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == exportJobId && j.TenantId == CurrentTenantId, ct);

        if (job == null)
        {
            return Result.Failure<ExportJobDto>(Error.NotFound("Export.NotFound", "Export job not found."));
        }

        return Result.Success(MapExportToDto(job));
    }

    public async Task<Result<FileStreamResultDto>> DownloadExportFileAsync(Guid exportJobId, CancellationToken ct = default)
    {
        var job = await _dbContext.ExportJobs
            .FirstOrDefaultAsync(j => j.Id == exportJobId && j.TenantId == CurrentTenantId, ct);

        if (job == null)
        {
            return Result.Failure<FileStreamResultDto>(Error.NotFound("Export.NotFound", "Export job not found."));
        }

        if (job.IsExpired)
        {
            job.Status = "Expired";
            await _dbContext.SaveChangesAsync(ct);
            return Result.Failure<FileStreamResultDto>(
                Error.Validation("Export.Expired", "This export file has expired and is no longer available."));
        }

        if (string.IsNullOrEmpty(job.StorageKey))
        {
            return Result.Failure<FileStreamResultDto>(
                Error.NotFound("Export.FileMissing", "The exported file storage key is missing."));
        }

        var streamResult = await _fileStorageService.GetFileAsync(job.StorageKey, ct);
        if (streamResult == null)
        {
            return Result.Failure<FileStreamResultDto>(
                Error.NotFound("Export.FileNotFound", "The export file was not found in storage."));
        }

        return Result.Success(streamResult);
    }

    public async Task<Result<PagedList<ExportJobDto>>> GetExportJobsAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.ExportJobs
            .AsNoTracking()
            .Where(j => j.TenantId == CurrentTenantId)
            .OrderByDescending(j => j.CreatedAtUtc);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(j => MapExportToDto(j))
            .ToListAsync(ct);

        return Result.Success(new PagedList<ExportJobDto>(items, total, pageNumber, pageSize));
    }

    public async Task<Result<int>> CleanupExpiredExportsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var expiredJobs = await _dbContext.ExportJobs
            .Where(j => j.ExpiresAtUtc <= now && j.Status != "Expired")
            .ToListAsync(ct);

        int cleaned = 0;
        foreach (var job in expiredJobs)
        {
            job.Status = "Expired";
            if (!string.IsNullOrEmpty(job.StorageKey))
            {
                try
                {
                    await _fileStorageService.DeleteFileAsync(job.StorageKey, ct);
                }
                catch { }
            }
            cleaned++;
        }

        if (cleaned > 0)
        {
            await _dbContext.SaveChangesAsync(ct);
            _logger.LogInformation("Cleaned up {Count} expired export job(s).", cleaned);
        }

        return Result.Success(cleaned);
    }

    private static ImportJobDto MapToDto(ImportJob j) => new()
    {
        Id = j.Id,
        TenantId = j.TenantId,
        EntityType = j.EntityType,
        OriginalFileName = j.OriginalFileName,
        FileFormat = j.FileFormat,
        Status = j.Status,
        ConflictPolicy = j.ConflictPolicy,
        TotalRows = j.TotalRows,
        ValidRows = j.ValidRows,
        InvalidRows = j.InvalidRows,
        ProcessedRows = j.ProcessedRows,
        SuccessfulRows = j.SuccessfulRows,
        FailedRows = j.FailedRows,
        CreatedAtUtc = j.CreatedAtUtc,
        StartedAtUtc = j.StartedAtUtc,
        CompletedAtUtc = j.CompletedAtUtc,
        FailureReason = j.FailureReason
    };

    private static ExportJobDto MapExportToDto(ExportJob j) => new()
    {
        Id = j.Id,
        TenantId = j.TenantId,
        EntityType = j.EntityType,
        FileFormat = j.FileFormat,
        Status = j.Status,
        FileName = j.FileName,
        FileSizeBytes = j.FileSizeBytes,
        TotalRecords = j.TotalRecords,
        DownloadUrl = $"/api/v1/exports/{j.Id}/download",
        ExpiresAtUtc = j.ExpiresAtUtc,
        CreatedAtUtc = j.CreatedAtUtc,
        CompletedAtUtc = j.CompletedAtUtc,
        FailureReason = j.FailureReason
    };
}
