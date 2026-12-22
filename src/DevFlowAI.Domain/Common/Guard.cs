namespace DevFlowAI.Domain.Common;

internal static class Guard
{
    public static string Required(string? value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{field}.Required", $"{field} is required.");
        }

        var trimmed = value.Trim();
        EnsureMaxLength(trimmed, field, maxLength);
        return trimmed;
    }

    public static string Optional(string? value, string field, int maxLength)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        EnsureMaxLength(trimmed, field, maxLength);
        return trimmed;
    }

    public static Guid NotEmpty(Guid value, string field)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException($"{field}.Required", $"{field} is required.");
        }

        return value;
    }

    public static T Defined<T>(T value, string field) where T : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new DomainException($"{field}.Invalid", $"{field} has an invalid value.");
        }

        return value;
    }

    private static void EnsureMaxLength(string value, string field, int maxLength)
    {
        if (value.Length > maxLength)
        {
            throw new DomainException($"{field}.TooLong", $"{field} must have at most {maxLength} characters.");
        }
    }
}
