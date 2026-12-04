using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Common.Pagination;

public static class PagedResult
{
    public static Result<PagedList<T>> Success<T>(PagedList<T> pagedList) =>
        Result.Success(pagedList);

    public static Result<PagedList<T>> Failure<T>(Error error) =>
        Result.Failure<PagedList<T>>(error);
}
