using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Storage;

namespace LMS.BuildingBlocks.Contracts.ImportExport;

public interface IImportExportService
{
    // Import Workflows
    Task<Result<ImportPreviewDto>> UploadAndValidateImportAsync(
        string entityType,
        string conflictPolicy,
        string fileName,
        Stream fileStream,
        CancellationToken ct = default);

    Task<Result<ImportJobDto>> ConfirmImportAsync(Guid importJobId, CancellationToken ct = default);
    Task<Result<bool>> CancelImportAsync(Guid importJobId, CancellationToken ct = default);
    Task<Result<ImportJobDto>> GetImportJobByIdAsync(Guid importJobId, CancellationToken ct = default);
    Task<Result<PagedList<ImportJobDto>>> GetImportJobsAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<List<ImportRowErrorDto>>> GetImportErrorsAsync(Guid importJobId, CancellationToken ct = default);

    // Export Workflows
    Task<Result<ExportJobDto>> CreateExportJobAsync(CreateExportRequest request, CancellationToken ct = default);
    Task<Result<ExportJobDto>> GetExportJobByIdAsync(Guid exportJobId, CancellationToken ct = default);
    Task<Result<FileStreamResultDto>> DownloadExportFileAsync(Guid exportJobId, CancellationToken ct = default);
    Task<Result<PagedList<ExportJobDto>>> GetExportJobsAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<int>> CleanupExpiredExportsAsync(CancellationToken ct = default);
}
