namespace LMS.BuildingBlocks.Application.Validation;

public sealed record ValidationError(string PropertyName, string ErrorMessage);
