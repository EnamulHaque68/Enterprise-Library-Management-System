using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Events;

public class LibraryEventService : ILibraryEventService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly INotificationService _notificationService;
    private readonly ILogger<LibraryEventService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public LibraryEventService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        INotificationService notificationService,
        ILogger<LibraryEventService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<Result<PagedList<LibraryEventDto>>> GetEventsAsync(
        LibraryEventFilterRequest request,
        CancellationToken ct = default)
    {
        var query = _dbContext.LibraryEvents
            .AsNoTracking()
            .Where(e => e.TenantId == CurrentTenantId);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(e =>
                e.Title.ToLower().Contains(term) ||
                (e.Description != null && e.Description.ToLower().Contains(term)) ||
                e.Category.ToLower().Contains(term) ||
                (e.OrganizerName != null && e.OrganizerName.ToLower().Contains(term)) ||
                (e.Venue != null && e.Venue.ToLower().Contains(term)));
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(e => e.BranchId == request.BranchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            query = query.Where(e => e.Category == request.Category);
        }

        if (!string.IsNullOrWhiteSpace(request.EventType))
        {
            query = query.Where(e => e.EventType == request.EventType);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(e => e.Status == request.Status);
        }

        if (request.FromDateUtc.HasValue)
        {
            query = query.Where(e => e.StartDateTimeUtc >= request.FromDateUtc.Value);
        }

        if (request.ToDateUtc.HasValue)
        {
            query = query.Where(e => e.EndDateTimeUtc <= request.ToDateUtc.Value);
        }

        if (request.PublicOnly == true)
        {
            query = query.Where(e => e.IsPublic && e.Status == "Published");
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.StartDateTimeUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => MapToDto(e))
            .ToListAsync(ct);

        var branchIds = items.Select(i => i.BranchId).Distinct().ToList();
        var branches = await _dbContext.Branches
            .AsNoTracking()
            .Where(b => branchIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, b => b.Name, ct);

        foreach (var item in items)
        {
            if (branches.TryGetValue(item.BranchId, out var bName))
            {
                item.BranchName = bName;
            }
        }

        return Result.Success(new PagedList<LibraryEventDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<LibraryEventDetailDto>> GetEventByIdAsync(Guid id, CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.NotFound("Event.NotFound", $"Library event '{id}' was not found."));
        }

        string? branchName = null;
        if (evt.BranchId != Guid.Empty)
        {
            branchName = await _dbContext.Branches
                .Where(b => b.Id == evt.BranchId && b.TenantId == CurrentTenantId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(ct);
        }

        var detail = MapToDetailDto(evt, branchName);

        var recentRegistrations = await _dbContext.EventRegistrations
            .AsNoTracking()
            .Where(r => r.LibraryEventId == evt.Id && r.TenantId == CurrentTenantId)
            .OrderByDescending(r => r.RegistrationDateUtc)
            .Take(10)
            .ToListAsync(ct);

        var memberIds = recentRegistrations.Select(r => r.MemberId).Distinct().ToList();
        var members = await _dbContext.Members
            .AsNoTracking()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => new { m.FullName, m.Email, m.MembershipNumber }, ct);

        detail.RecentRegistrations = recentRegistrations.Select(r => new EventRegistrationDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            LibraryEventId = r.LibraryEventId,
            EventTitle = evt.Title,
            EventStartDateUtc = evt.StartDateTimeUtc,
            MemberId = r.MemberId,
            MemberName = members.TryGetValue(r.MemberId, out var mem) ? mem.FullName : "Unknown",
            MemberEmail = mem?.Email ?? string.Empty,
            MembershipNumber = mem?.MembershipNumber ?? string.Empty,
            RegistrationDateUtc = r.RegistrationDateUtc,
            Status = r.Status,
            CancelledAtUtc = r.CancelledAtUtc,
            CancellationReason = r.CancellationReason,
            AttendedAtUtc = r.AttendedAtUtc,
            Notes = r.Notes
        }).ToList();

        return Result.Success(detail);
    }

    public async Task<Result<LibraryEventDetailDto>> CreateEventAsync(
        CreateLibraryEventRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.Validation("Event.InvalidTitle", "Event title is required."));
        }

        if (request.EndDateTimeUtc <= request.StartDateTimeUtc)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.Validation("Event.InvalidDates", "Event end time must be after the start time."));
        }

        if (request.MaxCapacity < 1)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.Validation("Event.InvalidCapacity", "Maximum capacity must be at least 1."));
        }

        var evt = new LibraryEvent(Guid.NewGuid(), CurrentTenantId)
        {
            BranchId = request.BranchId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim(),
            EventType = string.IsNullOrWhiteSpace(request.EventType) ? "InPerson" : request.EventType.Trim(),
            Venue = request.Venue?.Trim(),
            BannerImageUrl = request.BannerImageUrl?.Trim(),
            OrganizerName = request.OrganizerName?.Trim(),
            StartDateTimeUtc = request.StartDateTimeUtc,
            EndDateTimeUtc = request.EndDateTimeUtc,
            RegistrationOpenDateUtc = request.RegistrationOpenDateUtc,
            RegistrationCloseDateUtc = request.RegistrationCloseDateUtc,
            MaxCapacity = request.MaxCapacity,
            CurrentRegisteredCount = 0,
            CurrentAttendedCount = 0,
            Status = "Draft",
            IsPublic = request.IsPublic,
            IsRegistrationRequired = request.IsRegistrationRequired,
            AllowWaitlist = request.AllowWaitlist,
            EligibilityNotes = request.EligibilityNotes?.Trim(),
            AllowedMembershipTypeIds = request.AllowedMembershipTypeIds?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.LibraryEvents.Add(evt);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Library event '{Title}' ({Id}) created in Draft state.", evt.Title, evt.Id);

        return await GetEventByIdAsync(evt.Id, ct);
    }

    public async Task<Result<LibraryEventDetailDto>> UpdateEventAsync(
        Guid id,
        UpdateLibraryEventRequest request,
        CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.NotFound("Event.NotFound", $"Library event '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.Validation("Event.InvalidTitle", "Event title is required."));
        }

        if (request.EndDateTimeUtc <= request.StartDateTimeUtc)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.Validation("Event.InvalidDates", "Event end time must be after the start time."));
        }

        evt.BranchId = request.BranchId;
        evt.Title = request.Title.Trim();
        evt.Description = request.Description?.Trim();
        evt.Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim();
        evt.EventType = string.IsNullOrWhiteSpace(request.EventType) ? "InPerson" : request.EventType.Trim();
        evt.Venue = request.Venue?.Trim();
        evt.BannerImageUrl = request.BannerImageUrl?.Trim();
        evt.OrganizerName = request.OrganizerName?.Trim();
        evt.StartDateTimeUtc = request.StartDateTimeUtc;
        evt.EndDateTimeUtc = request.EndDateTimeUtc;
        evt.RegistrationOpenDateUtc = request.RegistrationOpenDateUtc;
        evt.RegistrationCloseDateUtc = request.RegistrationCloseDateUtc;
        evt.MaxCapacity = request.MaxCapacity < 1 ? 1 : request.MaxCapacity;
        evt.IsPublic = request.IsPublic;
        evt.IsRegistrationRequired = request.IsRegistrationRequired;
        evt.AllowWaitlist = request.AllowWaitlist;
        evt.EligibilityNotes = request.EligibilityNotes?.Trim();
        evt.AllowedMembershipTypeIds = request.AllowedMembershipTypeIds?.Trim();
        evt.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Library event '{Title}' ({Id}) updated.", evt.Title, evt.Id);

        return await GetEventByIdAsync(evt.Id, ct);
    }

    public async Task<Result<bool>> DeleteEventAsync(Guid id, CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<bool>(
                Error.NotFound("Event.NotFound", $"Library event '{id}' was not found."));
        }

        _dbContext.LibraryEvents.Remove(evt);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Library event ({Id}) deleted.", id);
        return Result.Success(true);
    }

    public async Task<Result<LibraryEventDetailDto>> PublishEventAsync(Guid id, CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.NotFound("Event.NotFound", $"Library event '{id}' was not found."));
        }

        evt.Status = "Published";
        evt.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Library event '{Title}' ({Id}) published.", evt.Title, evt.Id);

        return await GetEventByIdAsync(evt.Id, ct);
    }

    public async Task<Result<LibraryEventDetailDto>> CancelEventAsync(Guid id, string? reason, CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.NotFound("Event.NotFound", $"Library event '{id}' was not found."));
        }

        evt.Status = "Cancelled";
        evt.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Library event '{Title}' ({Id}) cancelled. Reason: {Reason}", evt.Title, evt.Id, reason);

        return await GetEventByIdAsync(evt.Id, ct);
    }

    public async Task<Result<LibraryEventDetailDto>> CompleteEventAsync(Guid id, CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<LibraryEventDetailDto>(
                Error.NotFound("Event.NotFound", $"Library event '{id}' was not found."));
        }

        evt.Status = "Completed";
        evt.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await GetEventByIdAsync(evt.Id, ct);
    }

    public async Task<Result<EventRegistrationDto>> RegisterForEventAsync(
        Guid eventId,
        RegisterForEventRequest request,
        CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == eventId && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<EventRegistrationDto>(
                Error.NotFound("Event.NotFound", $"Library event '{eventId}' was not found."));
        }

        if (evt.Status != "Published")
        {
            return Result.Failure<EventRegistrationDto>(
                Error.Validation("Event.NotOpenForRegistration", "Event is not published for registration."));
        }

        var now = DateTime.UtcNow;
        if (evt.RegistrationOpenDateUtc.HasValue && evt.RegistrationOpenDateUtc.Value > now)
        {
            return Result.Failure<EventRegistrationDto>(
                Error.Validation("Event.RegistrationNotOpen", "Registration is not yet open for this event."));
        }

        if (evt.RegistrationCloseDateUtc.HasValue && evt.RegistrationCloseDateUtc.Value < now)
        {
            return Result.Failure<EventRegistrationDto>(
                Error.Validation("Event.RegistrationClosed", "Registration deadline for this event has passed."));
        }

        // Resolve member
        var targetMemberId = request.MemberId;
        if (!targetMemberId.HasValue || targetMemberId.Value == Guid.Empty)
        {
            if (_currentUser.UserId.HasValue)
            {
                var resolved = await _dbContext.Members
                    .Where(m => m.TenantId == CurrentTenantId &&
                               (m.UserId == _currentUser.UserId.Value || (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)))
                    .Select(m => m.Id)
                    .FirstOrDefaultAsync(ct);

                if (resolved != Guid.Empty)
                {
                    targetMemberId = resolved;
                }
            }
        }

        if (!targetMemberId.HasValue || targetMemberId.Value == Guid.Empty)
        {
            return Result.Failure<EventRegistrationDto>(
                Error.Validation("Event.MemberRequired", "A valid library member record is required to register."));
        }

        var member = await _dbContext.Members
            .FirstOrDefaultAsync(m => m.Id == targetMemberId.Value && m.TenantId == CurrentTenantId, ct);

        if (member == null)
        {
            return Result.Failure<EventRegistrationDto>(
                Error.NotFound("Member.NotFound", "Member not found."));
        }

        // Duplicate registration check
        var existingReg = await _dbContext.EventRegistrations
            .FirstOrDefaultAsync(r => r.LibraryEventId == evt.Id &&
                                      r.MemberId == member.Id &&
                                      r.TenantId == CurrentTenantId &&
                                      (r.Status == "Registered" || r.Status == "Waitlisted"), ct);

        if (existingReg != null)
        {
            return Result.Failure<EventRegistrationDto>(
                Error.Conflict("Event.AlreadyRegistered", "You are already registered or waitlisted for this event."));
        }

        // Capacity and waitlist logic
        string registrationStatus;
        if (evt.CurrentRegisteredCount < evt.MaxCapacity)
        {
            registrationStatus = "Registered";
            evt.CurrentRegisteredCount++;
        }
        else if (evt.AllowWaitlist)
        {
            registrationStatus = "Waitlisted";
        }
        else
        {
            return Result.Failure<EventRegistrationDto>(
                Error.Validation("Event.EventIsFull", "This event has reached full capacity and waitlists are closed."));
        }

        var registration = new EventRegistration(Guid.NewGuid(), CurrentTenantId)
        {
            LibraryEventId = evt.Id,
            MemberId = member.Id,
            RegistrationDateUtc = DateTime.UtcNow,
            Status = registrationStatus,
            Notes = request.Notes?.Trim()
        };

        _dbContext.EventRegistrations.Add(registration);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Member {MemberName} ({MemberId}) registered for event '{Title}' ({EventId}) as {Status}.",
            member.FullName, member.Id, evt.Title, evt.Id, registrationStatus);

        // Generate in-app confirmation notification
        try
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
            {
                UserId = member.UserId,
                MemberId = member.Id,
                Type = "EventRegistration",
                Channel = "InApp",
                Subject = $"Registration Confirmed: {evt.Title}",
                Body = $"You have been successfully {registrationStatus.ToLowerInvariant()} for '{evt.Title}' scheduled for {evt.StartDateTimeUtc:yyyy-MM-dd HH:mm} UTC.",
                ReferenceId = registration.Id.ToString(),
                NavigationUrl = $"/member/events"
            }, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send notification for event registration {RegId}.", registration.Id);
        }

        return Result.Success(new EventRegistrationDto
        {
            Id = registration.Id,
            TenantId = registration.TenantId,
            LibraryEventId = evt.Id,
            EventTitle = evt.Title,
            EventStartDateUtc = evt.StartDateTimeUtc,
            MemberId = member.Id,
            MemberName = member.FullName,
            MemberEmail = member.Email,
            MembershipNumber = member.MembershipNumber,
            RegistrationDateUtc = registration.RegistrationDateUtc,
            Status = registration.Status,
            Notes = registration.Notes
        });
    }

    public async Task<Result<bool>> CancelRegistrationAsync(
        Guid registrationId,
        CancelEventRegistrationRequest request,
        CancellationToken ct = default)
    {
        var registration = await _dbContext.EventRegistrations
            .Include(r => r.LibraryEvent)
            .FirstOrDefaultAsync(r => r.Id == registrationId && r.TenantId == CurrentTenantId, ct);

        if (registration == null)
        {
            return Result.Failure<bool>(
                Error.NotFound("Registration.NotFound", $"Registration '{registrationId}' was not found."));
        }

        if (registration.Status == "Cancelled")
        {
            return Result.Success(true);
        }

        var wasRegistered = registration.Status == "Registered";
        registration.Status = "Cancelled";
        registration.CancelledAtUtc = DateTime.UtcNow;
        registration.CancellationReason = request.CancellationReason?.Trim();

        if (wasRegistered && registration.LibraryEvent != null)
        {
            registration.LibraryEvent.CurrentRegisteredCount = Math.Max(0, registration.LibraryEvent.CurrentRegisteredCount - 1);

            // Promote earliest waitlisted registration if available
            var nextWaitlisted = await _dbContext.EventRegistrations
                .Where(r => r.LibraryEventId == registration.LibraryEventId &&
                            r.Status == "Waitlisted" &&
                            r.TenantId == CurrentTenantId)
                .OrderBy(r => r.RegistrationDateUtc)
                .FirstOrDefaultAsync(ct);

            if (nextWaitlisted != null)
            {
                nextWaitlisted.Status = "Registered";
                registration.LibraryEvent.CurrentRegisteredCount++;
                _logger.LogInformation("Promoted waitlisted registration {RegId} to Registered for event {EventId}.",
                    nextWaitlisted.Id, registration.LibraryEventId);
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result.Success(true);
    }

    public async Task<Result<PagedList<EventRegistrationDto>>> GetEventRegistrationsAsync(
        Guid eventId,
        int pageNumber = 1,
        int pageSize = 50,
        CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventId && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<PagedList<EventRegistrationDto>>(
                Error.NotFound("Event.NotFound", $"Library event '{eventId}' was not found."));
        }

        var query = _dbContext.EventRegistrations
            .AsNoTracking()
            .Where(r => r.LibraryEventId == eventId && r.TenantId == CurrentTenantId);

        var totalCount = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(r => r.RegistrationDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var memberIds = paged.Select(r => r.MemberId).Distinct().ToList();
        var members = await _dbContext.Members
            .AsNoTracking()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => new { m.FullName, m.Email, m.MembershipNumber }, ct);

        var dtos = paged.Select(r => new EventRegistrationDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            LibraryEventId = r.LibraryEventId,
            EventTitle = evt.Title,
            EventStartDateUtc = evt.StartDateTimeUtc,
            MemberId = r.MemberId,
            MemberName = members.TryGetValue(r.MemberId, out var mem) ? mem.FullName : "Unknown",
            MemberEmail = mem?.Email ?? string.Empty,
            MembershipNumber = mem?.MembershipNumber ?? string.Empty,
            RegistrationDateUtc = r.RegistrationDateUtc,
            Status = r.Status,
            CancelledAtUtc = r.CancelledAtUtc,
            CancellationReason = r.CancellationReason,
            AttendedAtUtc = r.AttendedAtUtc,
            Notes = r.Notes
        }).ToList();

        return Result.Success(new PagedList<EventRegistrationDto>(dtos, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<List<EventRegistrationDto>>> GetMemberRegistrationsAsync(
        Guid memberId,
        CancellationToken ct = default)
    {
        var regs = await _dbContext.EventRegistrations
            .AsNoTracking()
            .Include(r => r.LibraryEvent)
            .Where(r => r.MemberId == memberId && r.TenantId == CurrentTenantId)
            .OrderByDescending(r => r.RegistrationDateUtc)
            .ToListAsync(ct);

        var member = await _dbContext.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == memberId && m.TenantId == CurrentTenantId, ct);

        var dtos = regs.Select(r => new EventRegistrationDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            LibraryEventId = r.LibraryEventId,
            EventTitle = r.LibraryEvent?.Title ?? "Unknown Event",
            EventStartDateUtc = r.LibraryEvent?.StartDateTimeUtc ?? DateTime.MinValue,
            MemberId = r.MemberId,
            MemberName = member?.FullName ?? "Member",
            MemberEmail = member?.Email ?? string.Empty,
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            RegistrationDateUtc = r.RegistrationDateUtc,
            Status = r.Status,
            CancelledAtUtc = r.CancelledAtUtc,
            CancellationReason = r.CancellationReason,
            AttendedAtUtc = r.AttendedAtUtc,
            Notes = r.Notes
        }).ToList();

        return Result.Success(dtos);
    }

    public async Task<Result<EventAttendanceDto>> MarkAttendanceAsync(
        Guid eventId,
        MarkAttendanceRequest request,
        CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .FirstOrDefaultAsync(e => e.Id == eventId && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<EventAttendanceDto>(
                Error.NotFound("Event.NotFound", $"Library event '{eventId}' was not found."));
        }

        var member = await _dbContext.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.MemberId && m.TenantId == CurrentTenantId, ct);

        if (member == null)
        {
            return Result.Failure<EventAttendanceDto>(
                Error.NotFound("Member.NotFound", "Member not found."));
        }

        // Find registration if exists
        var reg = await _dbContext.EventRegistrations
            .FirstOrDefaultAsync(r => r.LibraryEventId == evt.Id && r.MemberId == request.MemberId && r.TenantId == CurrentTenantId, ct);

        if (reg != null)
        {
            reg.Status = request.IsPresent ? "Attended" : "Absent";
            if (request.IsPresent)
            {
                reg.AttendedAtUtc = DateTime.UtcNow;
            }
        }

        var attendance = await _dbContext.EventAttendances
            .FirstOrDefaultAsync(a => a.LibraryEventId == evt.Id && a.MemberId == request.MemberId && a.TenantId == CurrentTenantId, ct);

        if (attendance == null)
        {
            attendance = new EventAttendance(Guid.NewGuid(), CurrentTenantId)
            {
                LibraryEventId = evt.Id,
                EventRegistrationId = reg?.Id ?? request.EventRegistrationId,
                MemberId = request.MemberId,
                MarkedByUserId = _currentUser.UserId,
                AttendanceTimeUtc = DateTime.UtcNow,
                IsPresent = request.IsPresent,
                Notes = request.Notes?.Trim()
            };
            _dbContext.EventAttendances.Add(attendance);
        }
        else
        {
            attendance.IsPresent = request.IsPresent;
            attendance.AttendanceTimeUtc = DateTime.UtcNow;
            attendance.MarkedByUserId = _currentUser.UserId;
            attendance.Notes = request.Notes?.Trim();
        }

        // Recalculate event attendance count
        var attendedCount = await _dbContext.EventAttendances
            .Where(a => a.LibraryEventId == evt.Id && a.IsPresent && a.TenantId == CurrentTenantId)
            .CountAsync(ct);

        evt.CurrentAttendedCount = attendedCount + (request.IsPresent && !attendance.IsPresent ? 1 : 0);

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Marked attendance for member {MemberId} at event {EventId}: {IsPresent}",
            request.MemberId, evt.Id, request.IsPresent);

        return Result.Success(new EventAttendanceDto
        {
            Id = attendance.Id,
            TenantId = attendance.TenantId,
            LibraryEventId = evt.Id,
            EventTitle = evt.Title,
            EventRegistrationId = attendance.EventRegistrationId,
            MemberId = member.Id,
            MemberName = member.FullName,
            MembershipNumber = member.MembershipNumber,
            AttendanceTimeUtc = attendance.AttendanceTimeUtc,
            IsPresent = attendance.IsPresent,
            Notes = attendance.Notes
        });
    }

    public async Task<Result<List<EventAttendanceDto>>> GetEventAttendanceAsync(
        Guid eventId,
        CancellationToken ct = default)
    {
        var evt = await _dbContext.LibraryEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventId && e.TenantId == CurrentTenantId, ct);

        if (evt == null)
        {
            return Result.Failure<List<EventAttendanceDto>>(
                Error.NotFound("Event.NotFound", $"Library event '{eventId}' was not found."));
        }

        var list = await _dbContext.EventAttendances
            .AsNoTracking()
            .Where(a => a.LibraryEventId == eventId && a.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var memberIds = list.Select(a => a.MemberId).Distinct().ToList();
        var members = await _dbContext.Members
            .AsNoTracking()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => new { m.FullName, m.MembershipNumber }, ct);

        var dtos = list.Select(a => new EventAttendanceDto
        {
            Id = a.Id,
            TenantId = a.TenantId,
            LibraryEventId = evt.Id,
            EventTitle = evt.Title,
            EventRegistrationId = a.EventRegistrationId,
            MemberId = a.MemberId,
            MemberName = members.TryGetValue(a.MemberId, out var mem) ? mem.FullName : "Member",
            MembershipNumber = mem?.MembershipNumber ?? string.Empty,
            AttendanceTimeUtc = a.AttendanceTimeUtc,
            IsPresent = a.IsPresent,
            Notes = a.Notes
        }).ToList();

        return Result.Success(dtos);
    }

    public async Task<Result<EventsDashboardStatsDto>> GetEventsDashboardStatsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var events = await _dbContext.LibraryEvents
            .AsNoTracking()
            .Where(e => e.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var programs = await _dbContext.ReadingPrograms
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var registrationsCount = await _dbContext.EventRegistrations
            .Where(r => r.TenantId == CurrentTenantId && r.Status == "Registered")
            .CountAsync(ct);

        var attendedCount = await _dbContext.EventAttendances
            .Where(a => a.TenantId == CurrentTenantId && a.IsPresent)
            .CountAsync(ct);

        var booksLoggedCount = await _dbContext.ReadingProgressLogs
            .Where(l => l.TenantId == CurrentTenantId)
            .SumAsync(l => (int?)l.ProgressUnits, ct) ?? 0;

        var stats = new EventsDashboardStatsDto
        {
            TotalEvents = events.Count,
            UpcomingEvents = events.Count(e => e.StartDateTimeUtc >= now && e.Status != "Cancelled"),
            CompletedEvents = events.Count(e => e.Status == "Completed" || (e.EndDateTimeUtc < now && e.Status != "Cancelled")),
            TotalRegistrations = registrationsCount,
            TotalAttended = attendedCount,
            ActiveReadingPrograms = programs.Count(p => p.Status == "Active"),
            EnrolledInPrograms = programs.Sum(p => p.EnrolledMembersCount),
            TotalBooksLogged = booksLoggedCount
        };

        return Result.Success(stats);
    }

    public async Task<Result<List<LibraryEventDto>>> GetPublicUpcomingEventsAsync(
        int count = 10,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var items = await _dbContext.LibraryEvents
            .AsNoTracking()
            .Where(e => e.TenantId == CurrentTenantId &&
                        e.IsPublic &&
                        e.Status == "Published" &&
                        e.EndDateTimeUtc >= now)
            .OrderBy(e => e.StartDateTimeUtc)
            .Take(count)
            .Select(e => MapToDto(e))
            .ToListAsync(ct);

        return Result.Success(items);
    }

    private static LibraryEventDto MapToDto(LibraryEvent e)
    {
        return new LibraryEventDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            BranchId = e.BranchId,
            Title = e.Title,
            Description = e.Description,
            Category = e.Category,
            EventType = e.EventType,
            Venue = e.Venue,
            BannerImageUrl = e.BannerImageUrl,
            OrganizerName = e.OrganizerName,
            StartDateTimeUtc = e.StartDateTimeUtc,
            EndDateTimeUtc = e.EndDateTimeUtc,
            RegistrationOpenDateUtc = e.RegistrationOpenDateUtc,
            RegistrationCloseDateUtc = e.RegistrationCloseDateUtc,
            MaxCapacity = e.MaxCapacity,
            CurrentRegisteredCount = e.CurrentRegisteredCount,
            CurrentAttendedCount = e.CurrentAttendedCount,
            Status = e.Status,
            IsPublished = e.IsPublished,
            IsPublic = e.IsPublic,
            IsRegistrationRequired = e.IsRegistrationRequired,
            AllowWaitlist = e.AllowWaitlist,
            EligibilityNotes = e.EligibilityNotes,
            AllowedMembershipTypeIds = e.AllowedMembershipTypeIds,
            CreatedAtUtc = e.CreatedAtUtc
        };
    }

    private static LibraryEventDetailDto MapToDetailDto(LibraryEvent e, string? branchName)
    {
        return new LibraryEventDetailDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            BranchId = e.BranchId,
            BranchName = branchName,
            Title = e.Title,
            Description = e.Description,
            Category = e.Category,
            EventType = e.EventType,
            Venue = e.Venue,
            BannerImageUrl = e.BannerImageUrl,
            OrganizerName = e.OrganizerName,
            StartDateTimeUtc = e.StartDateTimeUtc,
            EndDateTimeUtc = e.EndDateTimeUtc,
            RegistrationOpenDateUtc = e.RegistrationOpenDateUtc,
            RegistrationCloseDateUtc = e.RegistrationCloseDateUtc,
            MaxCapacity = e.MaxCapacity,
            CurrentRegisteredCount = e.CurrentRegisteredCount,
            CurrentAttendedCount = e.CurrentAttendedCount,
            Status = e.Status,
            IsPublished = e.IsPublished,
            IsPublic = e.IsPublic,
            IsRegistrationRequired = e.IsRegistrationRequired,
            AllowWaitlist = e.AllowWaitlist,
            EligibilityNotes = e.EligibilityNotes,
            AllowedMembershipTypeIds = e.AllowedMembershipTypeIds,
            CreatedAtUtc = e.CreatedAtUtc
        };
    }

    public async Task<Result<List<EventRegistrationDto>>> GetMyRegistrationsAsync(CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Success(new List<EventRegistrationDto>());
        }

        var memberId = await _dbContext.Members
            .AsNoTracking()
            .Where(m => m.TenantId == CurrentTenantId &&
                        (m.UserId == _currentUser.UserId.Value ||
                         (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)))
            .Select(m => m.Id)
            .FirstOrDefaultAsync(ct);

        if (memberId == Guid.Empty)
        {
            return Result.Success(new List<EventRegistrationDto>());
        }

        return await GetMemberRegistrationsAsync(memberId, ct);
    }
}
