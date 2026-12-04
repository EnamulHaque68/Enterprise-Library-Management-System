using LMS.BuildingBlocks.Application.Validation;

namespace LMS.BuildingBlocks.Application.Exceptions;

public class ApplicationValidationException : Exception
{
    public IReadOnlyCollection<ValidationError> Errors { get; }

    public ApplicationValidationException(IEnumerable<ValidationError> errors)
        : base("One or more validation failures have occurred.")
    {
        Errors = errors.ToList().AsReadOnly();
    }
}
