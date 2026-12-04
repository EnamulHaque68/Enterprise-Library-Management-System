using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Members;

public class MemberIdGenerator : IMemberIdGenerator
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<MemberIdGenerator> _logger;

    public MemberIdGenerator(
        LmsDbContext context,
        ITenantContext tenantContext,
        ILogger<MemberIdGenerator> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<string> GenerateMembershipNumberAsync(string prefix = "MEM", int? year = null, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var pfx = string.IsNullOrWhiteSpace(prefix) ? "MEM" : prefix.Trim().ToUpperInvariant();
        var yr = year ?? DateTime.UtcNow.Year;

        const int maxRetries = 3;
        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var sequence = await _context.MemberSequences
                    .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Prefix == pfx && s.Year == yr, ct);

                if (sequence == null)
                {
                    sequence = new MemberSequence(tenantId)
                    {
                        Prefix = pfx,
                        Year = yr,
                        LastSequence = 1
                    };
                    await _context.MemberSequences.AddAsync(sequence, ct);
                }
                else
                {
                    sequence.LastSequence++;
                }

                await _context.SaveChangesAsync(ct);
                return $"{pfx}-{yr}-{sequence.LastSequence:D5}";
            }
            catch (DbUpdateConcurrencyException) when (attempt < maxRetries)
            {
                _logger.LogWarning("Concurrency collision generating member number for prefix '{Prefix}' year '{Year}'. Retrying attempt {Attempt}...", pfx, yr, attempt);
                await Task.Delay(50 * attempt, ct);
            }
        }

        // Fallback fallback if concurrency retries exhausted
        var fallbackTicks = (DateTime.UtcNow.Ticks % 100000);
        return $"{pfx}-{yr}-{fallbackTicks:D5}";
    }

    public async Task<string> GenerateCardBarcodeAsync(string prefix = "CARD", CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var pfx = string.IsNullOrWhiteSpace(prefix) ? "CARD" : prefix.Trim().ToUpperInvariant();
        var yr = DateTime.UtcNow.Year;

        const int maxRetries = 3;
        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var sequence = await _context.MemberSequences
                    .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Prefix == pfx && s.Year == yr, ct);

                if (sequence == null)
                {
                    sequence = new MemberSequence(tenantId)
                    {
                        Prefix = pfx,
                        Year = yr,
                        LastSequence = 1
                    };
                    await _context.MemberSequences.AddAsync(sequence, ct);
                }
                else
                {
                    sequence.LastSequence++;
                }

                await _context.SaveChangesAsync(ct);
                return $"{pfx}-{yr}{sequence.LastSequence:D6}";
            }
            catch (DbUpdateConcurrencyException) when (attempt < maxRetries)
            {
                _logger.LogWarning("Concurrency collision generating card barcode for prefix '{Prefix}'. Retrying attempt {Attempt}...", pfx, attempt);
                await Task.Delay(50 * attempt, ct);
            }
        }

        var random = new Random().Next(100000, 999999);
        return $"{pfx}-{yr}{random}";
    }
}
