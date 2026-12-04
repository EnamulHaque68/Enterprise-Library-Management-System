using LMS.BuildingBlocks.Common.Results;
using MediatR;

namespace LMS.BuildingBlocks.Application.CQRS;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}
