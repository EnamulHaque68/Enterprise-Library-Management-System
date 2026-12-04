using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Communication;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Communication;

public class NotificationService : INotificationService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IEmailService _emailService;
    private readonly IRealtimeNotifier _realtimeNotifier;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IEmailService emailService,
        IRealtimeNotifier realtimeNotifier,
        ILogger<NotificationService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _emailService = emailService;
        _realtimeNotifier = realtimeNotifier;
        _logger = logger;
    }

    public async Task<PagedList<NotificationDto>> GetNotificationsAsync(NotificationFilterRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var query = _context.NotificationRecords.AsNoTracking();

        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            query = query.Where(n => n.TenantId == tenantId.Value);
        }

        if (request.UserId.HasValue)
        {
            query = query.Where(n => n.UserId == request.UserId.Value);
        }
        else if (_currentUser.IsAuthenticated && _currentUser.UserId.HasValue)
        {
            // By default filter by current user if not a global admin query
            query = query.Where(n => n.UserId == _currentUser.UserId.Value);
        }

        if (request.MemberId.HasValue)
        {
            query = query.Where(n => n.MemberId == request.MemberId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            query = query.Where(n => n.Type == request.Type);
        }

        if (!string.IsNullOrWhiteSpace(request.Channel))
        {
            query = query.Where(n => n.Channel == request.Channel);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(n => n.Status == request.Status);
        }

        if (request.IsRead.HasValue)
        {
            query = query.Where(n => n.IsRead == request.IsRead.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(n => n.Subject.ToLower().Contains(term) || n.Body.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var page = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 20 : request.PageSize;

        var items = await query
            .OrderByDescending(n => n.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => MapToDto(n))
            .ToListAsync(cancellationToken);

        return new PagedList<NotificationDto>(items, totalCount, page, pageSize);
    }

    public async Task<NotificationDto?> GetNotificationByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await _context.NotificationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

        return record == null ? null : MapToDto(record);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRecords
            .Where(n => n.UserId == userId && !n.IsRead)
            .CountAsync(cancellationToken);
    }

    public async Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await _context.NotificationRecords.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        if (record == null) return false;

        record.MarkAsRead();
        await _context.SaveChangesAsync(cancellationToken);

        if (record.UserId.HasValue)
        {
            var unreadCount = await GetUnreadCountAsync(record.UserId.Value, cancellationToken);
            await _realtimeNotifier.SendToUserAsync(record.UserId.Value, "UpdateUnreadCount", unreadCount, cancellationToken);
        }

        return true;
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var records = await _context.NotificationRecords
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        if (records.Count == 0) return 0;

        var now = DateTime.UtcNow;
        foreach (var r in records)
        {
            r.IsRead = true;
            r.ReadAtUtc = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _realtimeNotifier.SendToUserAsync(userId, "UpdateUnreadCount", 0, cancellationToken);

        return records.Count;
    }

    public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var record = new NotificationRecord(Guid.NewGuid(), tenantId)
        {
            UserId = request.UserId,
            MemberId = request.MemberId,
            Type = request.Type,
            Channel = request.Channel,
            Recipient = request.Recipient,
            Subject = request.Subject,
            Body = request.Body,
            ReferenceId = request.ReferenceId,
            NavigationUrl = request.NavigationUrl,
            Status = "Sent",
            SentAtUtc = DateTime.UtcNow,
            IsRead = false
        };

        await _context.NotificationRecords.AddAsync(record, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var dto = MapToDto(record);

        if (record.UserId.HasValue)
        {
            var unreadCount = await GetUnreadCountAsync(record.UserId.Value, cancellationToken);
            await _realtimeNotifier.SendToUserAsync(record.UserId.Value, "ReceiveNotification", dto, cancellationToken);
            await _realtimeNotifier.SendToUserAsync(record.UserId.Value, "UpdateUnreadCount", unreadCount, cancellationToken);
        }

        return dto;
    }

    public async Task<NotificationDto> DispatchTemplateNotificationAsync(DispatchNotificationRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;

        // 1. Resolve Template (check tenant override first, fallback to global)
        NotificationTemplate? template = null;
        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            template = await _context.NotificationTemplates
                .AsNoTracking()
                .FirstOrDefaultAsync(nt => nt.TemplateCode == request.TemplateCode && nt.TenantId == tenantId.Value && nt.IsActive, cancellationToken);
        }

        template ??= await _context.NotificationTemplates
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(nt => nt.TemplateCode == request.TemplateCode && nt.TenantId == Guid.Empty && nt.IsActive && !nt.IsDeleted, cancellationToken);

        var subject = template?.SubjectTemplate ?? $"Notification: {request.Type}";
        var body = template?.BodyTemplate ?? $"Notification regarding {request.Type}";

        // 2. Interpolate variables safely
        foreach (var kvp in request.Variables)
        {
            subject = subject.Replace($"{{{{{kvp.Key}}}}}", kvp.Value);
            body = body.Replace($"{{{{{kvp.Key}}}}}", kvp.Value);
        }

        // 3. Category & Preference evaluation
        var category = MapTypeToCategory(request.Type);
        var inAppAllowed = true;
        var emailAllowed = true;

        if (request.UserId.HasValue)
        {
            var preference = await _context.NotificationPreferences
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == request.UserId.Value && p.Category == category, cancellationToken);

            if (preference != null && !preference.IsMandatory)
            {
                inAppAllowed = preference.InAppEnabled;
                emailAllowed = preference.EmailEnabled;
            }
        }

        // 4. Create in-app record if allowed
        var record = new NotificationRecord(Guid.NewGuid(), tenantId)
        {
            UserId = request.UserId,
            MemberId = request.MemberId,
            Type = request.Type,
            Channel = request.PreferredChannel ?? (template?.Channel ?? "InApp"),
            Recipient = request.Recipient,
            Subject = subject,
            Body = body,
            ReferenceId = request.ReferenceId,
            NavigationUrl = request.NavigationUrl,
            Status = "Sent",
            SentAtUtc = DateTime.UtcNow,
            IsRead = false
        };

        if (inAppAllowed)
        {
            await _context.NotificationRecords.AddAsync(record, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // 5. Send Email if allowed and recipient is present
        if (emailAllowed && !string.IsNullOrWhiteSpace(request.Recipient))
        {
            try
            {
                await _emailService.SendEmailAsync(request.Recipient, subject, body, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deliver email notification for {Recipient}", request.Recipient);
                record.ErrorMessage = ex.Message;
                if (!inAppAllowed)
                {
                    record.Status = "Failed";
                    await _context.NotificationRecords.AddAsync(record, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }
        }

        var dto = MapToDto(record);

        // 6. Broadcast Real-Time via SignalR
        if (inAppAllowed && record.UserId.HasValue)
        {
            var unreadCount = await GetUnreadCountAsync(record.UserId.Value, cancellationToken);
            await _realtimeNotifier.SendToUserAsync(record.UserId.Value, "ReceiveNotification", dto, cancellationToken);
            await _realtimeNotifier.SendToUserAsync(record.UserId.Value, "UpdateUnreadCount", unreadCount, cancellationToken);
        }

        return dto;
    }

    public async Task<bool> RetryNotificationAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await _context.NotificationRecords.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        if (record == null) return false;

        try
        {
            if (record.Channel == "Email" && !string.IsNullOrWhiteSpace(record.Recipient))
            {
                await _emailService.SendEmailAsync(record.Recipient, record.Subject, record.Body, cancellationToken);
            }

            record.Status = "Sent";
            record.SentAtUtc = DateTime.UtcNow;
            record.ErrorMessage = null;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Retry failed for notification {Id}", id);
            record.Status = "Failed";
            record.ErrorMessage = ex.Message;
            await _context.SaveChangesAsync(cancellationToken);
            return false;
        }
    }

    public async Task<NotificationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var query = _context.NotificationRecords.AsNoTracking();
        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            query = query.Where(n => n.TenantId == tenantId.Value);
        }

        if (_currentUser.IsAuthenticated && _currentUser.UserId.HasValue)
        {
            query = query.Where(n => n.UserId == _currentUser.UserId.Value);
        }

        var total = await query.CountAsync(cancellationToken);
        var unread = await query.CountAsync(n => !n.IsRead, cancellationToken);
        var pending = await query.CountAsync(n => n.Status == "Pending", cancellationToken);
        var sent = await query.CountAsync(n => n.Status == "Sent", cancellationToken);
        var failed = await query.CountAsync(n => n.Status == "Failed", cancellationToken);

        return new NotificationSummaryDto
        {
            TotalCount = total,
            UnreadCount = unread,
            PendingCount = pending,
            SentCount = sent,
            FailedCount = failed
        };
    }

    // Preferences
    public async Task<IReadOnlyCollection<NotificationPreferenceDto>> GetUserPreferencesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var list = await _context.NotificationPreferences
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new NotificationPreferenceDto
            {
                Id = p.Id,
                UserId = p.UserId,
                Category = p.Category,
                InAppEnabled = p.InAppEnabled,
                EmailEnabled = p.EmailEnabled,
                IsMandatory = p.IsMandatory
            })
            .ToListAsync(cancellationToken);

        // If user has no preferences recorded yet, generate defaults
        var categories = new[]
        {
            ("Circulation", false),
            ("Reservations", false),
            ("Fines", false),
            ("Membership", false),
            ("Procurement", false),
            ("System", true)
        };

        if (list.Count == 0)
        {
            var defaults = new List<NotificationPreferenceDto>();
            foreach (var (cat, isMandatory) in categories)
            {
                defaults.Add(new NotificationPreferenceDto
                {
                    Id = Guid.Empty,
                    UserId = userId,
                    Category = cat,
                    InAppEnabled = true,
                    EmailEnabled = true,
                    IsMandatory = isMandatory
                });
            }
            return defaults;
        }

        return list;
    }

    public async Task<bool> UpdateUserPreferencesAsync(Guid userId, BatchUpdatePreferencesRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var existing = await _context.NotificationPreferences
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var item in request.Preferences)
        {
            var match = existing.FirstOrDefault(e => e.Category.Equals(item.Category, StringComparison.OrdinalIgnoreCase));
            var isMandatory = item.Category.Equals("System", StringComparison.OrdinalIgnoreCase);

            if (match != null)
            {
                // Mandatory categories cannot have notifications fully disabled
                match.InAppEnabled = isMandatory || item.InAppEnabled;
                match.EmailEnabled = isMandatory || item.EmailEnabled;
            }
            else
            {
                var pref = new NotificationPreference(Guid.NewGuid(), tenantId, userId, item.Category, isMandatory || item.InAppEnabled, isMandatory || item.EmailEnabled, isMandatory);
                await _context.NotificationPreferences.AddAsync(pref, cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Templates
    public async Task<IReadOnlyCollection<NotificationTemplateDto>> GetTemplatesAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var query = _context.NotificationTemplates.AsNoTracking();

        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            query = query.Where(nt => nt.TenantId == tenantId.Value || nt.TenantId == Guid.Empty);
        }

        return await query
            .OrderBy(nt => nt.TemplateCode)
            .Select(nt => new NotificationTemplateDto
            {
                Id = nt.Id,
                TenantId = nt.TenantId,
                TemplateCode = nt.TemplateCode,
                Name = nt.Name,
                Channel = nt.Channel,
                SubjectTemplate = nt.SubjectTemplate,
                BodyTemplate = nt.BodyTemplate,
                IsActive = nt.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<NotificationTemplateDto?> GetTemplateByCodeAsync(string templateCode, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        NotificationTemplate? template = null;
        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            template = await _context.NotificationTemplates
                .AsNoTracking()
                .FirstOrDefaultAsync(nt => nt.TemplateCode == templateCode && nt.TenantId == tenantId.Value, cancellationToken);
        }

        template ??= await _context.NotificationTemplates
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(nt => nt.TemplateCode == templateCode && nt.TenantId == Guid.Empty && !nt.IsDeleted, cancellationToken);

        return template == null ? null : new NotificationTemplateDto
        {
            Id = template.Id,
            TenantId = template.TenantId,
            TemplateCode = template.TemplateCode,
            Name = template.Name,
            Channel = template.Channel,
            SubjectTemplate = template.SubjectTemplate,
            BodyTemplate = template.BodyTemplate,
            IsActive = template.IsActive
        };
    }

    public async Task<NotificationTemplateDto> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var template = new NotificationTemplate(
            Guid.NewGuid(),
            tenantId,
            request.TemplateCode.Trim().ToUpperInvariant(),
            request.Name.Trim(),
            request.Channel,
            request.SubjectTemplate,
            request.BodyTemplate,
            request.IsActive);

        await _context.NotificationTemplates.AddAsync(template, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new NotificationTemplateDto
        {
            Id = template.Id,
            TenantId = template.TenantId,
            TemplateCode = template.TemplateCode,
            Name = template.Name,
            Channel = template.Channel,
            SubjectTemplate = template.SubjectTemplate,
            BodyTemplate = template.BodyTemplate,
            IsActive = template.IsActive
        };
    }

    public async Task<NotificationTemplateDto?> UpdateTemplateAsync(Guid id, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default)
    {
        var template = await _context.NotificationTemplates.FirstOrDefaultAsync(nt => nt.Id == id, cancellationToken);
        if (template == null) return null;

        template.Name = request.Name.Trim();
        template.Channel = request.Channel;
        template.SubjectTemplate = request.SubjectTemplate;
        template.BodyTemplate = request.BodyTemplate;
        template.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return new NotificationTemplateDto
        {
            Id = template.Id,
            TenantId = template.TenantId,
            TemplateCode = template.TemplateCode,
            Name = template.Name,
            Channel = template.Channel,
            SubjectTemplate = template.SubjectTemplate,
            BodyTemplate = template.BodyTemplate,
            IsActive = template.IsActive
        };
    }

    public async Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var template = await _context.NotificationTemplates.FirstOrDefaultAsync(nt => nt.Id == id, cancellationToken);
        if (template == null) return false;

        _context.NotificationTemplates.Remove(template);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static NotificationDto MapToDto(NotificationRecord n) => new()
    {
        Id = n.Id,
        UserId = n.UserId,
        MemberId = n.MemberId,
        Type = n.Type,
        Channel = n.Channel,
        Recipient = n.Recipient,
        Subject = n.Subject,
        Body = n.Body,
        Status = n.Status,
        SentAtUtc = n.SentAtUtc,
        ErrorMessage = n.ErrorMessage,
        IsRead = n.IsRead,
        ReadAtUtc = n.ReadAtUtc,
        ReferenceId = n.ReferenceId,
        NavigationUrl = n.NavigationUrl,
        CreatedAtUtc = n.CreatedAtUtc
    };

    private static string MapTypeToCategory(string type)
    {
        return type switch
        {
            "DueReminder" or "OverdueNotice" or "RenewalAlert" => "Circulation",
            "HoldAvailable" or "HoldExpiring" or "HoldCancelled" => "Reservations",
            "FineAlert" or "PaymentReceipt" => "Fines",
            "MembershipExpiring" or "MemberRegistered" => "Membership",
            "ProcurementAlert" or "PurchaseOrderAlert" => "Procurement",
            _ => "System"
        };
    }
}
