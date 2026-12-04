using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Members;

public class LibraryCardService : ILibraryCardService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly IMemberIdGenerator _idGenerator;
    private readonly ILogger<LibraryCardService> _logger;

    public LibraryCardService(
        LmsDbContext context,
        ITenantContext tenantContext,
        IMemberIdGenerator idGenerator,
        ILogger<LibraryCardService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _idGenerator = idGenerator;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<LibraryCardDto>>> GetCardsByMemberIdAsync(Guid memberId, CancellationToken ct = default)
    {
        var cards = await _context.LibraryCards
            .Include(c => c.Member)
            .AsNoTracking()
            .Where(c => c.MemberId == memberId && !c.IsDeleted)
            .OrderByDescending(c => c.IsPrimary)
            .ThenByDescending(c => c.CreatedAtUtc)
            .Select(c => new LibraryCardDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                MemberId = c.MemberId,
                MemberName = c.Member != null ? $"{c.Member.FirstName} {c.Member.LastName}".Trim() : string.Empty,
                CardNumber = c.CardNumber,
                Barcode = c.Barcode,
                IssueDate = c.IssueDate,
                ExpiryDate = c.ExpiryDate,
                Status = c.Status,
                IsPrimary = c.IsPrimary,
                Notes = c.Notes,
                CreatedAtUtc = c.CreatedAtUtc
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<LibraryCardDto>>(cards);
    }

    public async Task<Result<LibraryCardDto>> IssueCardAsync(IssueLibraryCardRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<LibraryCardDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var member = await _context.Members
            .FirstOrDefaultAsync(m => m.Id == request.MemberId && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<LibraryCardDto>(Error.NotFound("Member.NotFound", "The specified member does not exist."));

        string barcode;
        if (!string.IsNullOrWhiteSpace(request.Barcode))
        {
            barcode = request.Barcode.Trim();
            var barcodeExists = await _context.LibraryCards
                .AnyAsync(c => c.Barcode == barcode && !c.IsDeleted, ct);
            if (barcodeExists)
                return Result.Failure<LibraryCardDto>(Error.Conflict("Card.DuplicateBarcode", $"A card with barcode '{barcode}' already exists."));
        }
        else
        {
            barcode = await _idGenerator.GenerateCardBarcodeAsync("CARD", ct);
        }

        var cardNumber = !string.IsNullOrWhiteSpace(request.CardNumber) ? request.CardNumber.Trim() : barcode;

        // If this card is primary, demote existing active cards for this member
        if (request.IsPrimary)
        {
            var existingCards = await _context.LibraryCards
                .Where(c => c.MemberId == request.MemberId && c.IsPrimary && !c.IsDeleted)
                .ToListAsync(ct);

            foreach (var existing in existingCards)
            {
                existing.IsPrimary = false;
            }
        }

        var card = new LibraryCard(tenantId.Value)
        {
            MemberId = request.MemberId,
            CardNumber = cardNumber,
            Barcode = barcode,
            IssueDate = DateTime.UtcNow,
            ExpiryDate = request.ExpiryDate ?? member.MembershipExpiryDate,
            Status = "Active",
            IsPrimary = request.IsPrimary,
            Notes = request.Notes?.Trim()
        };

        await _context.LibraryCards.AddAsync(card, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Library card '{Barcode}' issued for member '{MemberNumber}'.", barcode, member.MembershipNumber);

        return Result.Success(new LibraryCardDto
        {
            Id = card.Id,
            TenantId = card.TenantId,
            MemberId = card.MemberId,
            MemberName = $"{member.FirstName} {member.LastName}".Trim(),
            CardNumber = card.CardNumber,
            Barcode = card.Barcode,
            IssueDate = card.IssueDate,
            ExpiryDate = card.ExpiryDate,
            Status = card.Status,
            IsPrimary = card.IsPrimary,
            Notes = card.Notes,
            CreatedAtUtc = card.CreatedAtUtc
        });
    }

    public async Task<Result<bool>> UpdateCardStatusAsync(Guid cardId, UpdateLibraryCardStatusRequest request, CancellationToken ct = default)
    {
        var card = await _context.LibraryCards
            .FirstOrDefaultAsync(c => c.Id == cardId && !c.IsDeleted, ct);

        if (card == null)
            return Result.Failure<bool>(Error.NotFound("Card.NotFound", "The specified library card was not found."));

        var validStatuses = new[] { "Active", "Lost", "Stolen", "Expired", "Deactivated" };
        var normalizedStatus = validStatuses.FirstOrDefault(s => s.Equals(request.Status.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedStatus == null)
            return Result.Failure<bool>(Error.Validation("Card.InvalidStatus", $"Invalid status '{request.Status}'. Allowed: {string.Join(", ", validStatuses)}"));

        card.Status = normalizedStatus;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            card.Notes = request.Notes.Trim();
        }

        // If card is lost/stolen/deactivated, and was primary, unset primary
        if (card.Status != "Active")
        {
            card.IsPrimary = false;
        }

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Card '{Barcode}' status updated to '{Status}'.", card.Barcode, card.Status);

        return Result.Success(true);
    }

    public async Task<Result<LibraryCardDto>> GetCardByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result.Failure<LibraryCardDto>(Error.Validation("Barcode.Required", "Barcode is required."));

        var normalized = barcode.Trim();
        var card = await _context.LibraryCards
            .Include(c => c.Member)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Barcode == normalized && !c.IsDeleted, ct);

        if (card == null)
            return Result.Failure<LibraryCardDto>(Error.NotFound("Card.NotFound", $"Card with barcode '{normalized}' was not found."));

        return Result.Success(new LibraryCardDto
        {
            Id = card.Id,
            TenantId = card.TenantId,
            MemberId = card.MemberId,
            MemberName = card.Member != null ? $"{card.Member.FirstName} {card.Member.LastName}".Trim() : string.Empty,
            CardNumber = card.CardNumber,
            Barcode = card.Barcode,
            IssueDate = card.IssueDate,
            ExpiryDate = card.ExpiryDate,
            Status = card.Status,
            IsPrimary = card.IsPrimary,
            Notes = card.Notes,
            CreatedAtUtc = card.CreatedAtUtc
        });
    }
}
