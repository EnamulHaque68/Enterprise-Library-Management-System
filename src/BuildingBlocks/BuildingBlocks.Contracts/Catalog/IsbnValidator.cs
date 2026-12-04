using System.Text.RegularExpressions;

namespace LMS.BuildingBlocks.Contracts.Catalog;

public record IsbnValidationResult(
    bool IsValid,
    string? NormalizedIsbn,
    string? IsbnType,
    string? ErrorMessage);

public interface IIsbnValidator
{
    IsbnValidationResult Validate(string? isbn);
    string Normalize(string? isbn);
    bool IsValidIsbn10(string isbn);
    bool IsValidIsbn13(string isbn);
    string Format(string isbn);
}

public class IsbnValidator : IIsbnValidator
{
    private static readonly Regex DisallowedCharactersRegex = new(@"[^0-9X]", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Normalize(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return string.Empty;

        return DisallowedCharactersRegex.Replace(isbn.Trim().ToUpperInvariant(), string.Empty);
    }

    public IsbnValidationResult Validate(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return new IsbnValidationResult(true, null, null, null);
        }

        var normalized = Normalize(isbn);

        if (normalized.Length == 10)
        {
            if (IsValidIsbn10(normalized))
            {
                return new IsbnValidationResult(true, normalized, "ISBN-10", null);
            }
            return new IsbnValidationResult(false, normalized, "ISBN-10", "Invalid ISBN-10 check digit.");
        }

        if (normalized.Length == 13)
        {
            if (IsValidIsbn13(normalized))
            {
                return new IsbnValidationResult(true, normalized, "ISBN-13", null);
            }
            return new IsbnValidationResult(false, normalized, "ISBN-13", "Invalid ISBN-13 check digit.");
        }

        return new IsbnValidationResult(false, normalized, null, $"ISBN must contain exactly 10 or 13 digits (excluding hyphens). Found {normalized.Length}.");
    }

    public bool IsValidIsbn10(string isbn)
    {
        var normalized = Normalize(isbn);
        if (normalized.Length != 10)
            return false;

        var sum = 0;
        for (var i = 0; i < 9; i++)
        {
            if (!char.IsDigit(normalized[i]))
                return false;

            sum += (normalized[i] - '0') * (10 - i);
        }

        char checkChar = normalized[9];
        int checkValue;
        if (checkChar == 'X')
        {
            checkValue = 10;
        }
        else if (char.IsDigit(checkChar))
        {
            checkValue = checkChar - '0';
        }
        else
        {
            return false;
        }

        sum += checkValue;
        return sum % 11 == 0;
    }

    public bool IsValidIsbn13(string isbn)
    {
        var normalized = Normalize(isbn);
        if (normalized.Length != 13)
            return false;

        // ISBN-13 must be all digits
        if (!normalized.All(char.IsDigit))
            return false;

        // Must start with 978 or 979
        if (!normalized.StartsWith("978") && !normalized.StartsWith("979"))
            return false;

        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            var digit = normalized[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        var checkDigit = (10 - (sum % 10)) % 10;
        var actualCheck = normalized[12] - '0';

        return checkDigit == actualCheck;
    }

    public string Format(string isbn)
    {
        var normalized = Normalize(isbn);
        if (normalized.Length == 13)
        {
            // Format 978-X-XX-XXXXXX-X or standard 978-0-13-468599-1
            return $"{normalized[..3]}-{normalized.Substring(3, 1)}-{normalized.Substring(4, 2)}-{normalized.Substring(6, 6)}-{normalized.Substring(12, 1)}";
        }
        if (normalized.Length == 10)
        {
            return $"{normalized[..1]}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 5)}-{normalized.Substring(9, 1)}";
        }
        return normalized;
    }
}
