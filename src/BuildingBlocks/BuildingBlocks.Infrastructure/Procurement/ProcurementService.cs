using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Procurement;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using IAccessionService = LMS.BuildingBlocks.Contracts.Inventory.IAccessionService;
using IBarcodeService = LMS.BuildingBlocks.Contracts.Inventory.IBarcodeService;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Procurement;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Procurement;

public class ProcurementService : IProcurementService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IAccessionService _accessionService;
    private readonly IBarcodeService _barcodeService;
    private readonly ILogger<ProcurementService> _logger;

    public ProcurementService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IAccessionService accessionService,
        IBarcodeService barcodeService,
        ILogger<ProcurementService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _accessionService = accessionService;
        _barcodeService = barcodeService;
        _logger = logger;
    }

    #region Vendors

    public async Task<Result<PagedList<VendorDto>>> GetVendorsPagedAsync(VendorFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<VendorDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Vendors
            .AsNoTracking()
            .Where(v => !v.IsDeleted);

        if (request.IsActive.HasValue)
            query = query.Where(v => v.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(v =>
                v.Name.ToLower().Contains(search) ||
                v.Code.ToLower().Contains(search) ||
                (v.ContactPerson != null && v.ContactPerson.ToLower().Contains(search)) ||
                (v.Email != null && v.Email.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderBy(v => v.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VendorDto
            {
                Id = v.Id,
                Name = v.Name,
                Code = v.Code,
                ContactPerson = v.ContactPerson,
                Email = v.Email,
                Phone = v.Phone,
                Address = v.Address,
                IsActive = v.IsActive,
                TaxId = v.TaxId,
                Website = v.Website,
                Notes = v.Notes,
                PurchaseOrderCount = v.PurchaseOrders.Count(po => !po.IsDeleted)
            })
            .ToListAsync(ct);

        return Result.Success(new PagedList<VendorDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<VendorDto>> GetVendorByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<VendorDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var vendor = await _context.Vendors
            .AsNoTracking()
            .Where(v => v.Id == id && !v.IsDeleted)
            .Select(v => new VendorDto
            {
                Id = v.Id,
                Name = v.Name,
                Code = v.Code,
                ContactPerson = v.ContactPerson,
                Email = v.Email,
                Phone = v.Phone,
                Address = v.Address,
                IsActive = v.IsActive,
                TaxId = v.TaxId,
                Website = v.Website,
                Notes = v.Notes,
                PurchaseOrderCount = v.PurchaseOrders.Count(po => !po.IsDeleted)
            })
            .FirstOrDefaultAsync(ct);

        if (vendor == null)
            return Result.Failure<VendorDto>(Error.NotFound("Vendor.NotFound", $"Vendor with ID '{id}' was not found."));

        return Result.Success(vendor);
    }

    public async Task<Result<VendorDto>> CreateVendorAsync(CreateVendorRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<VendorDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<VendorDto>(Error.Validation("Vendor.NameRequired", "Vendor name is required."));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<VendorDto>(Error.Validation("Vendor.CodeRequired", "Vendor code is required."));

        var code = request.Code.Trim().ToUpperInvariant();
        var exists = await _context.Vendors
            .AnyAsync(v => v.Code == code && !v.IsDeleted, ct);

        if (exists)
            return Result.Failure<VendorDto>(Error.Conflict("Vendor.DuplicateCode", $"Vendor with code '{code}' already exists."));

        var vendor = new Vendor
        {
            TenantId = tenantId.Value,
            Name = request.Name.Trim(),
            Code = code,
            ContactPerson = request.ContactPerson?.Trim(),
            Email = request.Email?.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim(),
            TaxId = request.TaxId?.Trim(),
            Website = request.Website?.Trim(),
            Notes = request.Notes?.Trim(),
            IsActive = true
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync(ct);

        return Result.Success(new VendorDto
        {
            Id = vendor.Id,
            Name = vendor.Name,
            Code = vendor.Code,
            ContactPerson = vendor.ContactPerson,
            Email = vendor.Email,
            Phone = vendor.Phone,
            Address = vendor.Address,
            IsActive = vendor.IsActive,
            TaxId = vendor.TaxId,
            Website = vendor.Website,
            Notes = vendor.Notes,
            PurchaseOrderCount = 0
        });
    }

    public async Task<Result<VendorDto>> UpdateVendorAsync(Guid id, UpdateVendorRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<VendorDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var vendor = await _context.Vendors
            .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

        if (vendor == null)
            return Result.Failure<VendorDto>(Error.NotFound("Vendor.NotFound", $"Vendor with ID '{id}' was not found."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<VendorDto>(Error.Validation("Vendor.NameRequired", "Vendor name is required."));

        vendor.Name = request.Name.Trim();
        vendor.ContactPerson = request.ContactPerson?.Trim();
        vendor.Email = request.Email?.Trim();
        vendor.Phone = request.Phone?.Trim();
        vendor.Address = request.Address?.Trim();
        vendor.TaxId = request.TaxId?.Trim();
        vendor.Website = request.Website?.Trim();
        vendor.Notes = request.Notes?.Trim();
        vendor.IsActive = request.IsActive;

        await _context.SaveChangesAsync(ct);

        var poCount = await _context.PurchaseOrders.CountAsync(po => po.VendorId == id && !po.IsDeleted, ct);

        return Result.Success(new VendorDto
        {
            Id = vendor.Id,
            Name = vendor.Name,
            Code = vendor.Code,
            ContactPerson = vendor.ContactPerson,
            Email = vendor.Email,
            Phone = vendor.Phone,
            Address = vendor.Address,
            IsActive = vendor.IsActive,
            TaxId = vendor.TaxId,
            Website = vendor.Website,
            Notes = vendor.Notes,
            PurchaseOrderCount = poCount
        });
    }

    public async Task<Result> DeactivateVendorAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure(Error.Validation("Tenant.Required", "Tenant context is required."));

        var vendor = await _context.Vendors
            .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

        if (vendor == null)
            return Result.Failure(Error.NotFound("Vendor.NotFound", $"Vendor with ID '{id}' was not found."));

        vendor.IsActive = false;
        await _context.SaveChangesAsync(ct);

        return Result.Success();
    }

    #endregion

    #region Acquisition / Purchase Requests

    public async Task<Result<PagedList<PurchaseRequestDto>>> GetPurchaseRequestsPagedAsync(PurchaseRequestFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<PurchaseRequestDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.PurchaseRequests
            .AsNoTracking()
            .Where(pr => !pr.IsDeleted);

        if (request.BranchId.HasValue)
            query = query.Where(pr => pr.BranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(pr => pr.Status == request.Status);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(pr =>
                pr.Title.ToLower().Contains(search) ||
                (pr.Author != null && pr.Author.ToLower().Contains(search)) ||
                (pr.Isbn != null && pr.Isbn.Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(pr => pr.RequestDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(pr => new PurchaseRequestDto
            {
                Id = pr.Id,
                BranchId = pr.BranchId,
                RequestedBy = pr.RequestedBy,
                RequestDateUtc = pr.RequestDateUtc,
                Status = pr.Status,
                Title = pr.Title,
                Author = pr.Author,
                Isbn = pr.Isbn,
                Quantity = pr.Quantity,
                EstimatedCost = pr.EstimatedCost,
                Justification = pr.Justification,
                BookId = pr.BookId,
                ReviewedBy = pr.ReviewedBy,
                ReviewDateUtc = pr.ReviewDateUtc,
                ReviewNotes = pr.ReviewNotes,
                PurchaseOrderId = pr.PurchaseOrderId
            })
            .ToListAsync(ct);

        return Result.Success(new PagedList<PurchaseRequestDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<PurchaseRequestDto>> GetPurchaseRequestByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseRequestDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var pr = await _context.PurchaseRequests
            .AsNoTracking()
            .Where(r => r.Id == id && !r.IsDeleted)
            .Select(r => new PurchaseRequestDto
            {
                Id = r.Id,
                BranchId = r.BranchId,
                RequestedBy = r.RequestedBy,
                RequestDateUtc = r.RequestDateUtc,
                Status = r.Status,
                Title = r.Title,
                Author = r.Author,
                Isbn = r.Isbn,
                Quantity = r.Quantity,
                EstimatedCost = r.EstimatedCost,
                Justification = r.Justification,
                BookId = r.BookId,
                ReviewedBy = r.ReviewedBy,
                ReviewDateUtc = r.ReviewDateUtc,
                ReviewNotes = r.ReviewNotes,
                PurchaseOrderId = r.PurchaseOrderId
            })
            .FirstOrDefaultAsync(ct);

        if (pr == null)
            return Result.Failure<PurchaseRequestDto>(Error.NotFound("PurchaseRequest.NotFound", $"Purchase request with ID '{id}' was not found."));

        return Result.Success(pr);
    }

    public async Task<Result<PurchaseRequestDto>> CreatePurchaseRequestAsync(CreatePurchaseRequestRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseRequestDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        if (string.IsNullOrWhiteSpace(request.Title))
            return Result.Failure<PurchaseRequestDto>(Error.Validation("PurchaseRequest.TitleRequired", "Title is required."));

        if (request.Quantity <= 0)
            return Result.Failure<PurchaseRequestDto>(Error.Validation("PurchaseRequest.InvalidQuantity", "Quantity must be greater than zero."));

        var branchExists = await _context.Branches.AnyAsync(b => b.Id == request.BranchId && !b.IsDeleted, ct);
        if (!branchExists)
            return Result.Failure<PurchaseRequestDto>(Error.NotFound("Branch.NotFound", $"Branch with ID '{request.BranchId}' was not found."));

        var currentUserId = _currentUser.UserId?.ToString() ?? _currentUser.Username ?? "system";

        var pr = new PurchaseRequest
        {
            TenantId = tenantId.Value,
            BranchId = request.BranchId,
            Title = request.Title.Trim(),
            Author = request.Author?.Trim(),
            Isbn = request.Isbn?.Trim(),
            Quantity = request.Quantity,
            EstimatedCost = request.EstimatedCost,
            Justification = request.Justification?.Trim(),
            BookId = request.BookId,
            Status = "Pending",
            RequestedBy = currentUserId,
            RequestDateUtc = DateTime.UtcNow
        };

        _context.PurchaseRequests.Add(pr);
        await _context.SaveChangesAsync(ct);

        return Result.Success(new PurchaseRequestDto
        {
            Id = pr.Id,
            BranchId = pr.BranchId,
            RequestedBy = pr.RequestedBy,
            RequestDateUtc = pr.RequestDateUtc,
            Status = pr.Status,
            Title = pr.Title,
            Author = pr.Author,
            Isbn = pr.Isbn,
            Quantity = pr.Quantity,
            EstimatedCost = pr.EstimatedCost,
            Justification = pr.Justification,
            BookId = pr.BookId
        });
    }

    public async Task<Result<PurchaseRequestDto>> UpdatePurchaseRequestAsync(Guid id, UpdatePurchaseRequestRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseRequestDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var pr = await _context.PurchaseRequests
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);

        if (pr == null)
            return Result.Failure<PurchaseRequestDto>(Error.NotFound("PurchaseRequest.NotFound", $"Purchase request with ID '{id}' was not found."));

        if (pr.Status != "Pending")
            return Result.Failure<PurchaseRequestDto>(Error.Validation("PurchaseRequest.CannotModify", $"Cannot modify purchase request in '{pr.Status}' status."));

        if (string.IsNullOrWhiteSpace(request.Title))
            return Result.Failure<PurchaseRequestDto>(Error.Validation("PurchaseRequest.TitleRequired", "Title is required."));

        if (request.Quantity <= 0)
            return Result.Failure<PurchaseRequestDto>(Error.Validation("PurchaseRequest.InvalidQuantity", "Quantity must be greater than zero."));

        pr.Title = request.Title.Trim();
        pr.Author = request.Author?.Trim();
        pr.Isbn = request.Isbn?.Trim();
        pr.Quantity = request.Quantity;
        pr.EstimatedCost = request.EstimatedCost;
        pr.Justification = request.Justification?.Trim();
        pr.BookId = request.BookId;

        await _context.SaveChangesAsync(ct);

        return Result.Success(new PurchaseRequestDto
        {
            Id = pr.Id,
            BranchId = pr.BranchId,
            RequestedBy = pr.RequestedBy,
            RequestDateUtc = pr.RequestDateUtc,
            Status = pr.Status,
            Title = pr.Title,
            Author = pr.Author,
            Isbn = pr.Isbn,
            Quantity = pr.Quantity,
            EstimatedCost = pr.EstimatedCost,
            Justification = pr.Justification,
            BookId = pr.BookId,
            ReviewedBy = pr.ReviewedBy,
            ReviewDateUtc = pr.ReviewDateUtc,
            ReviewNotes = pr.ReviewNotes,
            PurchaseOrderId = pr.PurchaseOrderId
        });
    }

    public async Task<Result<PurchaseRequestDto>> ReviewPurchaseRequestAsync(Guid id, ReviewPurchaseRequestRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseRequestDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var pr = await _context.PurchaseRequests
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);

        if (pr == null)
            return Result.Failure<PurchaseRequestDto>(Error.NotFound("PurchaseRequest.NotFound", $"Purchase request with ID '{id}' was not found."));

        if (pr.Status != "Pending")
            return Result.Failure<PurchaseRequestDto>(Error.Validation("PurchaseRequest.InvalidStatusForReview", $"Only Pending requests can be reviewed. Current status: '{pr.Status}'."));

        var reviewerId = _currentUser.UserId?.ToString() ?? _currentUser.Username ?? "admin";

        // Separation of duties enforcement: Requester cannot approve their own request
        if (!string.IsNullOrWhiteSpace(pr.RequestedBy) &&
            (string.Equals(pr.RequestedBy, _currentUser.UserId?.ToString(), StringComparison.OrdinalIgnoreCase) ||
             string.Equals(pr.RequestedBy, _currentUser.Username, StringComparison.OrdinalIgnoreCase)))
        {
            return Result.Failure<PurchaseRequestDto>(Error.Validation("Procurement.CannotApproveOwnRequest", "Users cannot review or approve their own purchase requests. Separation of duties is required."));
        }

        pr.Status = request.Approved ? "Approved" : "Rejected";
        pr.ReviewedBy = reviewerId;
        pr.ReviewDateUtc = DateTime.UtcNow;
        pr.ReviewNotes = request.Notes?.Trim();

        await _context.SaveChangesAsync(ct);

        return Result.Success(new PurchaseRequestDto
        {
            Id = pr.Id,
            BranchId = pr.BranchId,
            RequestedBy = pr.RequestedBy,
            RequestDateUtc = pr.RequestDateUtc,
            Status = pr.Status,
            Title = pr.Title,
            Author = pr.Author,
            Isbn = pr.Isbn,
            Quantity = pr.Quantity,
            EstimatedCost = pr.EstimatedCost,
            Justification = pr.Justification,
            BookId = pr.BookId,
            ReviewedBy = pr.ReviewedBy,
            ReviewDateUtc = pr.ReviewDateUtc,
            ReviewNotes = pr.ReviewNotes,
            PurchaseOrderId = pr.PurchaseOrderId
        });
    }

    #endregion

    #region Purchase Orders

    public async Task<Result<PagedList<PurchaseOrderDto>>> GetPurchaseOrdersPagedAsync(PurchaseOrderFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<PurchaseOrderDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.PurchaseOrders
            .Include(po => po.Vendor)
            .Include(po => po.Items)
            .AsNoTracking()
            .Where(po => !po.IsDeleted);

        if (request.VendorId.HasValue)
            query = query.Where(po => po.VendorId == request.VendorId.Value);

        if (request.BranchId.HasValue)
            query = query.Where(po => po.BranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(po => po.Status == request.Status);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(po =>
                po.OrderNumber.ToLower().Contains(search) ||
                (po.Vendor != null && po.Vendor.Name.ToLower().Contains(search)) ||
                po.Items.Any(i => i.Title.ToLower().Contains(search) || (i.Isbn != null && i.Isbn.Contains(search))));
        }

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var orders = await query
            .OrderByDescending(po => po.OrderDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var dtos = orders.Select(po => MapToOrderDto(po)).ToList();

        return Result.Success(new PagedList<PurchaseOrderDto>(dtos, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<PurchaseOrderDto>> GetPurchaseOrderByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{id}' was not found."));

        return Result.Success(MapToOrderDto(po));
    }

    public async Task<Result<PurchaseOrderDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var vendor = await _context.Vendors
            .FirstOrDefaultAsync(v => v.Id == request.VendorId && !v.IsDeleted, ct);

        if (vendor == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("Vendor.NotFound", $"Vendor with ID '{request.VendorId}' was not found."));

        if (!vendor.IsActive)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Vendor.Inactive", $"Vendor '{vendor.Name}' is inactive."));

        var branchExists = await _context.Branches.AnyAsync(b => b.Id == request.BranchId && !b.IsDeleted, ct);
        if (!branchExists)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("Branch.NotFound", $"Branch with ID '{request.BranchId}' was not found."));

        if (request.Items == null || request.Items.Count == 0)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrder.ItemsRequired", "A purchase order must contain at least one item."));

        foreach (var item in request.Items)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
                return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrderItem.TitleRequired", "All items must have a title."));

            if (item.Quantity <= 0)
                return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrderItem.InvalidQuantity", $"Item '{item.Title}' has invalid quantity. Must be > 0."));

            if (item.UnitPrice < 0)
                return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrderItem.InvalidPrice", $"Item '{item.Title}' unit price cannot be negative."));
        }

        var orderNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var currentUserId = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "system";

        var po = new PurchaseOrder
        {
            TenantId = tenantId.Value,
            VendorId = request.VendorId,
            BranchId = request.BranchId,
            OrderNumber = orderNumber,
            OrderDateUtc = DateTime.UtcNow,
            ExpectedDeliveryDateUtc = request.ExpectedDeliveryDateUtc,
            Status = "Draft",
            Notes = request.Notes?.Trim(),
            CreatedBy = currentUserId,
            TotalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice)
        };

        foreach (var itemReq in request.Items)
        {
            var item = new PurchaseOrderItem
            {
                TenantId = tenantId.Value,
                PurchaseOrderId = po.Id,
                Title = itemReq.Title.Trim(),
                Author = itemReq.Author?.Trim(),
                Isbn = itemReq.Isbn?.Trim(),
                Quantity = itemReq.Quantity,
                UnitPrice = itemReq.UnitPrice,
                ReceivedQuantity = 0,
                BookId = itemReq.BookId,
                PurchaseRequestId = itemReq.PurchaseRequestId
            };
            po.Items.Add(item);

            // Link purchase request if provided
            if (itemReq.PurchaseRequestId.HasValue)
            {
                var pr = await _context.PurchaseRequests
                    .FirstOrDefaultAsync(r => r.Id == itemReq.PurchaseRequestId.Value && !r.IsDeleted, ct);
                if (pr != null)
                {
                    pr.Status = "Ordered";
                    pr.PurchaseOrderId = po.Id;
                }
            }
        }

        _context.PurchaseOrders.Add(po);
        await _context.SaveChangesAsync(ct);

        po.Vendor = vendor;
        return Result.Success(MapToOrderDto(po));
    }

    public async Task<Result<PurchaseOrderDto>> UpdatePurchaseOrderAsync(Guid id, UpdatePurchaseOrderRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{id}' was not found."));

        if (po.Status != "Draft")
            return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrder.CannotModify", $"Cannot modify purchase order in '{po.Status}' status. Only Draft orders can be updated."));

        if (request.Items != null && request.Items.Count > 0)
        {
            _context.PurchaseOrderItems.RemoveRange(po.Items);
            po.Items.Clear();

            foreach (var itemReq in request.Items)
            {
                if (string.IsNullOrWhiteSpace(itemReq.Title))
                    return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrderItem.TitleRequired", "All items must have a title."));

                if (itemReq.Quantity <= 0)
                    return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrderItem.InvalidQuantity", $"Item '{itemReq.Title}' has invalid quantity. Must be > 0."));

                var item = new PurchaseOrderItem
                {
                    TenantId = tenantId.Value,
                    PurchaseOrderId = po.Id,
                    Title = itemReq.Title.Trim(),
                    Author = itemReq.Author?.Trim(),
                    Isbn = itemReq.Isbn?.Trim(),
                    Quantity = itemReq.Quantity,
                    UnitPrice = itemReq.UnitPrice,
                    ReceivedQuantity = 0,
                    BookId = itemReq.BookId,
                    PurchaseRequestId = itemReq.PurchaseRequestId
                };
                po.Items.Add(item);
            }

            po.TotalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
        }

        po.ExpectedDeliveryDateUtc = request.ExpectedDeliveryDateUtc;
        po.Notes = request.Notes?.Trim();

        await _context.SaveChangesAsync(ct);

        return Result.Success(MapToOrderDto(po));
    }

    public async Task<Result<PurchaseOrderDto>> SubmitPurchaseOrderAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{id}' was not found."));

        if (po.Status != "Draft")
            return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrder.InvalidStatusForSubmit", $"Only Draft purchase orders can be submitted. Current status: '{po.Status}'."));

        po.Status = "Submitted";
        await _context.SaveChangesAsync(ct);

        return Result.Success(MapToOrderDto(po));
    }

    public async Task<Result<PurchaseOrderDto>> ApprovePurchaseOrderAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{id}' was not found."));

        if (po.Status != "Submitted" && po.Status != "Draft")
            return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrder.InvalidStatusForApproval", $"Purchase order in '{po.Status}' status cannot be approved."));

        var currentUserId = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "admin";
        po.Status = "Approved";
        po.ApprovedBy = currentUserId;
        po.ApprovedDateUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result.Success(MapToOrderDto(po));
    }

    public async Task<Result<PurchaseOrderDto>> IssuePurchaseOrderAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{id}' was not found."));

        if (po.Status != "Approved")
            return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrder.InvalidStatusForIssue", $"Purchase order must be in 'Approved' status to issue to vendor. Current: '{po.Status}'."));

        po.Status = "Issued";
        await _context.SaveChangesAsync(ct);

        return Result.Success(MapToOrderDto(po));
    }

    public async Task<Result<PurchaseOrderDto>> CancelPurchaseOrderAsync(Guid id, string? reason = null, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PurchaseOrderDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<PurchaseOrderDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{id}' was not found."));

        if (po.Status == "Completed" || po.Status == "Cancelled")
            return Result.Failure<PurchaseOrderDto>(Error.Validation("PurchaseOrder.CannotCancel", $"Cannot cancel purchase order in '{po.Status}' status."));

        po.Status = "Cancelled";
        if (!string.IsNullOrWhiteSpace(reason))
        {
            po.Notes = string.IsNullOrWhiteSpace(po.Notes) ? $"Cancelled: {reason}" : $"{po.Notes} | Cancelled: {reason}";
        }

        await _context.SaveChangesAsync(ct);

        return Result.Success(MapToOrderDto(po));
    }

    #endregion

    #region Goods Receiving & Catalog/Copy Integration

    public async Task<Result<GoodsReceiptDto>> ReceivePurchaseOrderAsync(Guid purchaseOrderId, ReceivePurchaseOrderRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<GoodsReceiptDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var po = await _context.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == purchaseOrderId && !o.IsDeleted, ct);

        if (po == null)
            return Result.Failure<GoodsReceiptDto>(Error.NotFound("PurchaseOrder.NotFound", $"Purchase order with ID '{purchaseOrderId}' was not found."));

        if (po.Status != "Issued" && po.Status != "PartiallyReceived" && po.Status != "Approved")
        {
            return Result.Failure<GoodsReceiptDto>(Error.Validation("PurchaseOrder.InvalidStatusForReceiving", $"Cannot receive items for purchase order in '{po.Status}' status. Order must be Issued or PartiallyReceived."));
        }

        if (request.Items == null || request.Items.Count == 0)
        {
            return Result.Failure<GoodsReceiptDto>(Error.Validation("GoodsReceipt.ItemsRequired", "Must provide at least one item to receive."));
        }

        // Validate items belong to PO and cumulative quantity <= ordered quantity (Over-receiving prevention)
        foreach (var reqItem in request.Items)
        {
            var poi = po.Items.FirstOrDefault(i => i.Id == reqItem.PurchaseOrderItemId);
            if (poi == null)
                return Result.Failure<GoodsReceiptDto>(Error.NotFound("PurchaseOrderItem.NotFound", $"Purchase order item with ID '{reqItem.PurchaseOrderItemId}' does not belong to this purchase order."));

            if (reqItem.QuantityReceived < 0)
                return Result.Failure<GoodsReceiptDto>(Error.Validation("GoodsReceipt.NegativeQuantity", $"Received quantity cannot be negative for item '{poi.Title}'."));

            var remaining = poi.Quantity - poi.ReceivedQuantity;
            if (reqItem.QuantityReceived > remaining)
            {
                return Result.Failure<GoodsReceiptDto>(Error.Validation("Procurement.OverReceivingDisallowed", $"Received quantity ({reqItem.QuantityReceived}) exceeds remaining ordered quantity ({remaining}) for item '{poi.Title}'."));
            }
        }

        var receivedBy = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "system";
        var receiptNumber = $"GR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var goodsReceipt = new GoodsReceipt
        {
            TenantId = tenantId.Value,
            PurchaseOrderId = po.Id,
            ReceiptNumber = receiptNumber,
            ReceiptDateUtc = DateTime.UtcNow,
            ReceivedBy = receivedBy,
            Notes = request.Notes?.Trim(),
            InvoiceNumber = request.InvoiceNumber?.Trim(),
            InvoiceDateUtc = request.InvoiceDateUtc,
            InvoiceAmount = request.InvoiceAmount > 0 ? request.InvoiceAmount : request.Items.Sum(i => i.QuantityReceived * i.UnitCost)
        };

        _context.GoodsReceipts.Add(goodsReceipt);

        var createdCopies = new List<BookCopy>();

        foreach (var reqItem in request.Items)
        {
            var poi = po.Items.First(i => i.Id == reqItem.PurchaseOrderItemId);

            var unitCost = reqItem.UnitCost > 0 ? reqItem.UnitCost : poi.UnitPrice;

            var grItem = new GoodsReceiptItem
            {
                TenantId = tenantId.Value,
                GoodsReceiptId = goodsReceipt.Id,
                PurchaseOrderItemId = poi.Id,
                ReceivedQuantity = reqItem.QuantityReceived,
                RejectedQuantity = reqItem.QuantityRejected,
                RejectionReason = reqItem.RejectionReason?.Trim(),
                UnitCost = unitCost
            };
            goodsReceipt.Items.Add(grItem);

            // Update PO item received quantity
            poi.ReceivedQuantity += reqItem.QuantityReceived;

            // For each accepted copy, integrate with Catalog & Physical Inventory
            if (reqItem.QuantityReceived > 0)
            {
                // 1. Catalog Match or Create
                Book? book = null;

                if (reqItem.CatalogBookId.HasValue)
                {
                    book = await _context.Books
                        .FirstOrDefaultAsync(b => b.Id == reqItem.CatalogBookId.Value && !b.IsDeleted, ct);
                }

                if (book == null && poi.BookId.HasValue)
                {
                    book = await _context.Books
                        .FirstOrDefaultAsync(b => b.Id == poi.BookId.Value && !b.IsDeleted, ct);
                }

                if (book == null && !string.IsNullOrWhiteSpace(poi.Isbn))
                {
                    book = await _context.Books
                        .FirstOrDefaultAsync(b => b.ISBN13 == poi.Isbn && !b.IsDeleted, ct);
                }

                if (book == null)
                {
                    book = await _context.Books
                        .FirstOrDefaultAsync(b => b.Title.ToLower() == poi.Title.ToLower() && !b.IsDeleted, ct);
                }

                if (book == null)
                {
                    // Create new bibliographic Book record in catalog
                    book = new Book
                    {
                        TenantId = tenantId.Value,
                        Title = poi.Title,
                        ISBN13 = poi.Isbn,
                        Status = "Active",
                        IsActive = true,
                        Language = "English"
                    };
                    _context.Books.Add(book);
                    await _context.SaveChangesAsync(ct);
                }

                // Link matched book back to order item
                poi.BookId = book.Id;

                // 2. Create physical BookCopy records
                for (int i = 0; i < reqItem.QuantityReceived; i++)
                {
                    var accessionResult = await _accessionService.GenerateAccessionNumberAsync("ACC", null, ct);
                    var accessionNumber = accessionResult.IsSuccess ? accessionResult.Value : $"ACC-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
                    var barcode = $"BC{DateTime.UtcNow:yyyyMMdd}{Random.Shared.Next(100000, 999999)}";

                    var copy = new BookCopy
                    {
                        TenantId = tenantId.Value,
                        BookId = book.Id,
                        BranchId = po.BranchId,
                        LocationId = reqItem.LocationId,
                        AccessionNumber = accessionNumber,
                        Barcode = barcode,
                        Status = "Available",
                        Condition = "New",
                        Price = unitCost,
                        AcquisitionDate = goodsReceipt.ReceiptDateUtc,
                        AcquisitionSource = po.Vendor?.Name ?? "Supplier Delivery",
                        Notes = $"Procured via PO {po.OrderNumber}, Receipt {receiptNumber}",
                        IsActive = true
                    };

                    _context.BookCopies.Add(copy);

                    var inventoryTx = new InventoryTransaction
                    {
                        TenantId = tenantId.Value,
                        BookCopyId = copy.Id,
                        TransactionType = "InitialRegistration",
                        DestinationBranchId = po.BranchId,
                        DestinationLocationId = reqItem.LocationId,
                        PreviousStatus = null,
                        NewStatus = "Available",
                        PreviousCondition = null,
                        NewCondition = "New",
                        PerformedBy = receivedBy,
                        TransactionDateUtc = DateTime.UtcNow,
                        Reason = "Procurement Receiving",
                        Notes = $"Receipt {receiptNumber} under PO {po.OrderNumber}"
                    };
                    _context.InventoryTransactions.Add(inventoryTx);

                    createdCopies.Add(copy);
                }
            }
        }

        // Re-evaluate PO status
        bool allCompleted = po.Items.All(i => i.ReceivedQuantity >= i.Quantity);
        bool anyReceived = po.Items.Any(i => i.ReceivedQuantity > 0);

        if (allCompleted)
        {
            po.Status = "Completed";
        }
        else if (anyReceived)
        {
            po.Status = "PartiallyReceived";
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Processed GoodsReceipt {ReceiptNumber} for PO {OrderNumber}. Created {Count} physical copies.",
            receiptNumber, po.OrderNumber, createdCopies.Count);

        return Result.Success(new GoodsReceiptDto
        {
            Id = goodsReceipt.Id,
            PurchaseOrderId = po.Id,
            OrderNumber = po.OrderNumber,
            VendorName = po.Vendor?.Name ?? string.Empty,
            ReceiptNumber = goodsReceipt.ReceiptNumber,
            ReceiptDateUtc = goodsReceipt.ReceiptDateUtc,
            ReceivedBy = goodsReceipt.ReceivedBy,
            Notes = goodsReceipt.Notes,
            InvoiceNumber = goodsReceipt.InvoiceNumber,
            InvoiceDateUtc = goodsReceipt.InvoiceDateUtc,
            InvoiceAmount = goodsReceipt.InvoiceAmount,
            Items = goodsReceipt.Items.Select(gri =>
            {
                var poi = po.Items.First(i => i.Id == gri.PurchaseOrderItemId);
                return new GoodsReceiptItemDto
                {
                    Id = gri.Id,
                    GoodsReceiptId = gri.GoodsReceiptId,
                    PurchaseOrderItemId = gri.PurchaseOrderItemId,
                    ItemTitle = poi.Title,
                    ItemIsbn = poi.Isbn,
                    ReceivedQuantity = gri.ReceivedQuantity,
                    RejectedQuantity = gri.RejectedQuantity,
                    RejectionReason = gri.RejectionReason,
                    UnitCost = gri.UnitCost
                };
            }).ToList()
        });
    }

    public async Task<Result<PagedList<GoodsReceiptDto>>> GetGoodsReceiptsPagedAsync(GoodsReceiptFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<GoodsReceiptDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.GoodsReceipts
            .Include(gr => gr.PurchaseOrder)
                .ThenInclude(po => po!.Vendor)
            .Include(gr => gr.Items)
                .ThenInclude(gri => gri.PurchaseOrderItem)
            .AsNoTracking()
            .Where(gr => !gr.IsDeleted);

        if (request.PurchaseOrderId.HasValue)
            query = query.Where(gr => gr.PurchaseOrderId == request.PurchaseOrderId.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(gr =>
                gr.ReceiptNumber.ToLower().Contains(search) ||
                (gr.InvoiceNumber != null && gr.InvoiceNumber.ToLower().Contains(search)) ||
                (gr.PurchaseOrder != null && gr.PurchaseOrder.OrderNumber.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var receipts = await query
            .OrderByDescending(gr => gr.ReceiptDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var dtos = receipts.Select(gr => new GoodsReceiptDto
        {
            Id = gr.Id,
            PurchaseOrderId = gr.PurchaseOrderId,
            OrderNumber = gr.PurchaseOrder?.OrderNumber ?? string.Empty,
            VendorName = gr.PurchaseOrder?.Vendor?.Name ?? string.Empty,
            ReceiptNumber = gr.ReceiptNumber,
            ReceiptDateUtc = gr.ReceiptDateUtc,
            ReceivedBy = gr.ReceivedBy,
            Notes = gr.Notes,
            InvoiceNumber = gr.InvoiceNumber,
            InvoiceDateUtc = gr.InvoiceDateUtc,
            InvoiceAmount = gr.InvoiceAmount,
            Items = gr.Items.Select(gri => new GoodsReceiptItemDto
            {
                Id = gri.Id,
                GoodsReceiptId = gri.GoodsReceiptId,
                PurchaseOrderItemId = gri.PurchaseOrderItemId,
                ItemTitle = gri.PurchaseOrderItem?.Title ?? string.Empty,
                ItemIsbn = gri.PurchaseOrderItem?.Isbn,
                ReceivedQuantity = gri.ReceivedQuantity,
                RejectedQuantity = gri.RejectedQuantity,
                RejectionReason = gri.RejectionReason,
                UnitCost = gri.UnitCost
            }).ToList()
        }).ToList();

        return Result.Success(new PagedList<GoodsReceiptDto>(dtos, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<GoodsReceiptDto>> GetGoodsReceiptByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<GoodsReceiptDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var gr = await _context.GoodsReceipts
            .Include(r => r.PurchaseOrder)
                .ThenInclude(po => po!.Vendor)
            .Include(r => r.Items)
                .ThenInclude(gri => gri.PurchaseOrderItem)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);

        if (gr == null)
            return Result.Failure<GoodsReceiptDto>(Error.NotFound("GoodsReceipt.NotFound", $"Goods receipt with ID '{id}' was not found."));

        return Result.Success(new GoodsReceiptDto
        {
            Id = gr.Id,
            PurchaseOrderId = gr.PurchaseOrderId,
            OrderNumber = gr.PurchaseOrder?.OrderNumber ?? string.Empty,
            VendorName = gr.PurchaseOrder?.Vendor?.Name ?? string.Empty,
            ReceiptNumber = gr.ReceiptNumber,
            ReceiptDateUtc = gr.ReceiptDateUtc,
            ReceivedBy = gr.ReceivedBy,
            Notes = gr.Notes,
            InvoiceNumber = gr.InvoiceNumber,
            InvoiceDateUtc = gr.InvoiceDateUtc,
            InvoiceAmount = gr.InvoiceAmount,
            Items = gr.Items.Select(gri => new GoodsReceiptItemDto
            {
                Id = gri.Id,
                GoodsReceiptId = gri.GoodsReceiptId,
                PurchaseOrderItemId = gri.PurchaseOrderItemId,
                ItemTitle = gri.PurchaseOrderItem?.Title ?? string.Empty,
                ItemIsbn = gri.PurchaseOrderItem?.Isbn,
                ReceivedQuantity = gri.ReceivedQuantity,
                RejectedQuantity = gri.RejectedQuantity,
                RejectionReason = gri.RejectionReason,
                UnitCost = gri.UnitCost
            }).ToList()
        });
    }

    #endregion

    #region Dashboard

    public async Task<Result<ProcurementDashboardDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ProcurementDashboardDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var activeVendors = await _context.Vendors.CountAsync(v => v.IsActive && !v.IsDeleted, ct);
        var pendingRequests = await _context.PurchaseRequests.CountAsync(pr => pr.Status == "Pending" && !pr.IsDeleted, ct);
        var openOrders = await _context.PurchaseOrders.CountAsync(po => (po.Status == "Submitted" || po.Status == "Approved" || po.Status == "Issued" || po.Status == "PartiallyReceived") && !po.IsDeleted, ct);
        var completedOrders = await _context.PurchaseOrders.CountAsync(po => po.Status == "Completed" && !po.IsDeleted, ct);

        var firstOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var spentThisMonth = await _context.GoodsReceipts
            .Where(gr => gr.ReceiptDateUtc >= firstOfMonth && !gr.IsDeleted)
            .SumAsync(gr => (decimal?)gr.InvoiceAmount, ct) ?? 0m;

        var spentAllTime = await _context.GoodsReceipts
            .Where(gr => !gr.IsDeleted)
            .SumAsync(gr => (decimal?)gr.InvoiceAmount, ct) ?? 0m;

        var recentOrdersRaw = await _context.PurchaseOrders
            .Include(po => po.Vendor)
            .Include(po => po.Items)
            .AsNoTracking()
            .Where(po => !po.IsDeleted)
            .OrderByDescending(po => po.OrderDateUtc)
            .Take(5)
            .ToListAsync(ct);

        var recentReceiptsRaw = await _context.GoodsReceipts
            .Include(gr => gr.PurchaseOrder)
                .ThenInclude(po => po!.Vendor)
            .Include(gr => gr.Items)
                .ThenInclude(gri => gri.PurchaseOrderItem)
            .AsNoTracking()
            .Where(gr => !gr.IsDeleted)
            .OrderByDescending(gr => gr.ReceiptDateUtc)
            .Take(5)
            .ToListAsync(ct);

        return Result.Success(new ProcurementDashboardDto
        {
            ActiveVendorsCount = activeVendors,
            PendingRequestsCount = pendingRequests,
            OpenOrdersCount = openOrders,
            CompletedOrdersCount = completedOrders,
            TotalSpentThisMonth = spentThisMonth,
            TotalSpentAllTime = spentAllTime,
            RecentOrders = recentOrdersRaw.Select(MapToOrderDto).ToList(),
            RecentReceipts = recentReceiptsRaw.Select(gr => new GoodsReceiptDto
            {
                Id = gr.Id,
                PurchaseOrderId = gr.PurchaseOrderId,
                OrderNumber = gr.PurchaseOrder?.OrderNumber ?? string.Empty,
                VendorName = gr.PurchaseOrder?.Vendor?.Name ?? string.Empty,
                ReceiptNumber = gr.ReceiptNumber,
                ReceiptDateUtc = gr.ReceiptDateUtc,
                ReceivedBy = gr.ReceivedBy,
                Notes = gr.Notes,
                InvoiceNumber = gr.InvoiceNumber,
                InvoiceDateUtc = gr.InvoiceDateUtc,
                InvoiceAmount = gr.InvoiceAmount,
                Items = gr.Items.Select(gri => new GoodsReceiptItemDto
                {
                    Id = gri.Id,
                    GoodsReceiptId = gri.GoodsReceiptId,
                    PurchaseOrderItemId = gri.PurchaseOrderItemId,
                    ItemTitle = gri.PurchaseOrderItem?.Title ?? string.Empty,
                    ItemIsbn = gri.PurchaseOrderItem?.Isbn,
                    ReceivedQuantity = gri.ReceivedQuantity,
                    RejectedQuantity = gri.RejectedQuantity,
                    RejectionReason = gri.RejectionReason,
                    UnitCost = gri.UnitCost
                }).ToList()
            }).ToList()
        });
    }

    #endregion

    #region Helpers

    private static PurchaseOrderDto MapToOrderDto(PurchaseOrder po)
    {
        return new PurchaseOrderDto
        {
            Id = po.Id,
            VendorId = po.VendorId,
            VendorName = po.Vendor?.Name ?? string.Empty,
            BranchId = po.BranchId,
            OrderNumber = po.OrderNumber,
            OrderDateUtc = po.OrderDateUtc,
            ExpectedDeliveryDateUtc = po.ExpectedDeliveryDateUtc,
            Status = po.Status,
            TotalAmount = po.TotalAmount,
            Notes = po.Notes,
            CreatedBy = po.CreatedBy,
            ApprovedBy = po.ApprovedBy,
            ApprovedDateUtc = po.ApprovedDateUtc,
            TotalOrderedCount = po.Items.Sum(i => i.Quantity),
            TotalReceivedCount = po.Items.Sum(i => i.ReceivedQuantity),
            Items = po.Items.Select(i => new PurchaseOrderItemDto
            {
                Id = i.Id,
                PurchaseOrderId = i.PurchaseOrderId,
                Title = i.Title,
                Author = i.Author,
                Isbn = i.Isbn,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                ReceivedQuantity = i.ReceivedQuantity,
                BookId = i.BookId,
                PurchaseRequestId = i.PurchaseRequestId
            }).ToList()
        };
    }

    #endregion
}
