namespace LMS.BuildingBlocks.Common.Guards;

public static class Guard
{
    public static T AgainstNull<T>(T? input, string parameterName, string? message = null)
        where T : class
    {
        if (input is null)
        {
            throw new ArgumentNullException(parameterName, message ?? $"Argument '{parameterName}' cannot be null.");
        }

        return input;
    }

    public static string AgainstNullOrWhiteSpace(string? input, string parameterName, string? message = null)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException(message ?? $"Argument '{parameterName}' cannot be null, empty, or whitespace.", parameterName);
        }

        return input;
    }

    public static string AgainstNullOrEmpty(string? input, string parameterName, string? message = null)
    {
        if (string.IsNullOrEmpty(input))
        {
            throw new ArgumentException(message ?? $"Argument '{parameterName}' cannot be null or empty.", parameterName);
        }

        return input;
    }

    public static int AgainstNegativeOrZero(int input, string parameterName, string? message = null)
    {
        if (input <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, message ?? $"Argument '{parameterName}' must be greater than zero.");
        }

        return input;
    }

    public static long AgainstNegativeOrZero(long input, string parameterName, string? message = null)
    {
        if (input <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, message ?? $"Argument '{parameterName}' must be greater than zero.");
        }

        return input;
    }

    public static decimal AgainstNegativeOrZero(decimal input, string parameterName, string? message = null)
    {
        if (input <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, message ?? $"Argument '{parameterName}' must be greater than zero.");
        }

        return input;
    }

    public static int AgainstNegative(int input, string parameterName, string? message = null)
    {
        if (input < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, message ?? $"Argument '{parameterName}' cannot be negative.");
        }

        return input;
    }

    public static decimal AgainstNegative(decimal input, string parameterName, string? message = null)
    {
        if (input < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, message ?? $"Argument '{parameterName}' cannot be negative.");
        }

        return input;
    }

    public static Guid AgainstDefault(Guid input, string parameterName, string? message = null)
    {
        if (input == Guid.Empty)
        {
            throw new ArgumentException(message ?? $"Argument '{parameterName}' cannot be an empty GUID.", parameterName);
        }

        return input;
    }
}
