using System.Text;

namespace LMS.BuildingBlocks.Infrastructure.ImportExport;

public static class CsvHelperUtility
{
    private static readonly char[] DangerousFormulaPrefixes = { '=', '+', '-', '@', '\t', '\r' };

    /// <summary>
    /// Neutralizes CSV Formula Injection (DDE attacks) by prepending a single quote
    /// if the string starts with =, +, -, @, tab, or carriage return.
    /// </summary>
    public static string SanitizeForCsvFormulaInjection(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;

        var trimmed = value.TrimStart();
        if (trimmed.Length > 0 && DangerousFormulaPrefixes.Contains(trimmed[0]))
        {
            return $"'{value}";
        }

        return value;
    }

    /// <summary>
    /// Parses an RFC 4180 compliant CSV stream into rows of field values.
    /// Handles quoted strings, escaped quotes (""), commas, and multi-line fields.
    /// </summary>
    public static List<List<string>> ParseCsv(Stream stream, Encoding? encoding = null)
    {
        encoding ??= Encoding.UTF8;
        using var reader = new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks: true, bufferSize: 4096, leaveOpen: true);

        var rows = new List<List<string>>();
        var currentRow = new List<string>();
        var currentField = new StringBuilder();
        bool inQuotes = false;

        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            currentField.Append('"');
                            i++; // Skip escaped quote
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        currentField.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        currentRow.Add(currentField.ToString().Trim());
                        currentField.Clear();
                    }
                    else
                    {
                        currentField.Append(c);
                    }
                }
            }

            if (inQuotes)
            {
                currentField.Append('\n');
            }
            else
            {
                currentRow.Add(currentField.ToString().Trim());
                currentField.Clear();
                if (currentRow.Any(f => !string.IsNullOrWhiteSpace(f)))
                {
                    rows.Add(currentRow);
                }
                currentRow = new List<string>();
            }
        }

        if (currentField.Length > 0 || currentRow.Count > 0)
        {
            currentRow.Add(currentField.ToString().Trim());
            if (currentRow.Any(f => !string.IsNullOrWhiteSpace(f)))
            {
                rows.Add(currentRow);
            }
        }

        return rows;
    }

    /// <summary>
    /// Generates RFC 4180 CSV bytes from headers and data rows, automatically applying
    /// formula injection sanitization and field quoting.
    /// </summary>
    public static byte[] WriteCsv(IEnumerable<string> headers, IEnumerable<IEnumerable<string?>> rows)
    {
        var sb = new StringBuilder();

        // Write header
        sb.AppendLine(string.Join(",", headers.Select(EscapeField)));

        // Write data rows
        foreach (var row in rows)
        {
            var sanitizedFields = row.Select(val =>
            {
                var sanitized = SanitizeForCsvFormulaInjection(val);
                return EscapeField(sanitized);
            });
            sb.AppendLine(string.Join(",", sanitizedFields));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string EscapeField(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "\"\"";

        bool mustQuote = value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        var escaped = value.Replace("\"", "\"\"");

        return mustQuote ? $"\"{escaped}\"" : (escaped.Contains(' ') ? $"\"{escaped}\"" : escaped);
    }
}
