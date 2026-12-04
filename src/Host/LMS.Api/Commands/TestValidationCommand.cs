using FluentValidation;
using LMS.BuildingBlocks.Application.CQRS;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.Api.Commands;

public sealed record TestValidationCommand(string Name, string Email, int Age) : ICommand<TestValidationResponse>;

public sealed record TestValidationResponse(string Message, DateTime ProcessedAtUtc);

public class TestValidationCommandValidator : AbstractValidator<TestValidationCommand>
{
    public TestValidationCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.");

        RuleFor(x => x.Age)
            .GreaterThan(0).WithMessage("Age must be greater than 0.")
            .LessThanOrEqualTo(150).WithMessage("Age must be realistic.");
    }
}

public class TestValidationCommandHandler : ICommandHandler<TestValidationCommand, TestValidationResponse>
{
    public Task<Result<TestValidationResponse>> Handle(TestValidationCommand request, CancellationToken cancellationToken)
    {
        var response = new TestValidationResponse(
            $"Validation successful for '{request.Name}' ({request.Email})",
            DateTime.UtcNow);

        return Task.FromResult(Result.Success(response));
    }
}
