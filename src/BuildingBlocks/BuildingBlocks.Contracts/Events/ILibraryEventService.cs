using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Events;

public interface ILibraryEventService
{
    // Event Management
    Task<Result<PagedList<LibraryEventDto>>> GetEventsAsync(LibraryEventFilterRequest request, CancellationToken ct = default);
    Task<Result<LibraryEventDetailDto>> GetEventByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<LibraryEventDetailDto>> CreateEventAsync(CreateLibraryEventRequest request, CancellationToken ct = default);
    Task<Result<LibraryEventDetailDto>> UpdateEventAsync(Guid id, UpdateLibraryEventRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteEventAsync(Guid id, CancellationToken ct = default);

    // Lifecycle
    Task<Result<LibraryEventDetailDto>> PublishEventAsync(Guid id, CancellationToken ct = default);
    Task<Result<LibraryEventDetailDto>> CancelEventAsync(Guid id, string? reason, CancellationToken ct = default);
    Task<Result<LibraryEventDetailDto>> CompleteEventAsync(Guid id, CancellationToken ct = default);

    // Registration & Capacity
    Task<Result<EventRegistrationDto>> RegisterForEventAsync(Guid eventId, RegisterForEventRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelRegistrationAsync(Guid registrationId, CancelEventRegistrationRequest request, CancellationToken ct = default);
    Task<Result<PagedList<EventRegistrationDto>>> GetEventRegistrationsAsync(Guid eventId, int pageNumber = 1, int pageSize = 50, CancellationToken ct = default);
    Task<Result<List<EventRegistrationDto>>> GetMemberRegistrationsAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<List<EventRegistrationDto>>> GetMyRegistrationsAsync(CancellationToken ct = default);

    // Attendance
    Task<Result<EventAttendanceDto>> MarkAttendanceAsync(Guid eventId, MarkAttendanceRequest request, CancellationToken ct = default);
    Task<Result<List<EventAttendanceDto>>> GetEventAttendanceAsync(Guid eventId, CancellationToken ct = default);

    // Dashboard & Public
    Task<Result<EventsDashboardStatsDto>> GetEventsDashboardStatsAsync(CancellationToken ct = default);
    Task<Result<List<LibraryEventDto>>> GetPublicUpcomingEventsAsync(int count = 10, CancellationToken ct = default);
}
