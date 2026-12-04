using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Events;

public interface IReadingProgramService
{
    // Program Management
    Task<Result<PagedList<ReadingProgramDto>>> GetReadingProgramsAsync(ReadingProgramFilterRequest request, CancellationToken ct = default);
    Task<Result<ReadingProgramDetailDto>> GetReadingProgramByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<ReadingProgramDetailDto>> CreateReadingProgramAsync(CreateReadingProgramRequest request, CancellationToken ct = default);
    Task<Result<ReadingProgramDetailDto>> UpdateReadingProgramAsync(Guid id, UpdateReadingProgramRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteReadingProgramAsync(Guid id, CancellationToken ct = default);

    // Lifecycle
    Task<Result<ReadingProgramDetailDto>> ActivateReadingProgramAsync(Guid id, CancellationToken ct = default);
    Task<Result<ReadingProgramDetailDto>> CloseReadingProgramAsync(Guid id, CancellationToken ct = default);

    // Enrollment & Progress Tracking
    Task<Result<ReadingProgramEnrollmentDto>> EnrollMemberAsync(Guid programId, EnrollInReadingProgramRequest request, CancellationToken ct = default);
    Task<Result<ReadingProgressLogDto>> LogProgressAsync(LogReadingProgressRequest request, CancellationToken ct = default);
    Task<Result<List<ReadingProgramEnrollmentDto>>> GetMemberEnrollmentsAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<List<ReadingProgramEnrollmentDto>>> GetMyEnrollmentsAsync(CancellationToken ct = default);
    Task<Result<ReadingProgramEnrollmentDto>> GetEnrollmentDetailsAsync(Guid enrollmentId, CancellationToken ct = default);
    Task<Result<PagedList<ReadingProgramEnrollmentDto>>> GetProgramEnrollmentsAsync(Guid programId, int pageNumber = 1, int pageSize = 50, CancellationToken ct = default);
}
