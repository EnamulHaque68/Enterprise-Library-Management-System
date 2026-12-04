using LMS.BuildingBlocks.Common.Results;
using MediatR;

namespace LMS.BuildingBlocks.Application.CQRS;

public interface ICommand : IRequest<Result>
{
}
