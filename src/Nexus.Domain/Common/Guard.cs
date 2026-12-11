namespace Nexus.Domain.Common;

/// <summary>
/// Validaciones defensivas reutilizables para proteger los invariantes de las entidades.
/// </summary>
internal static class Guard
{
    public static string RequiredText(string? value, int maxLength, string code, string fieldName)
    {
        var normalized = value?.Trim();

        if (string.IsNullOrEmpty(normalized))
        {
            throw new DomainException(code, $"El campo '{fieldName}' es obligatorio.");
        }

        if (normalized.Length > maxLength)
        {
            throw new DomainException(code, $"El campo '{fieldName}' no puede superar {maxLength} caracteres.");
        }

        return normalized;
    }

    public static int PositiveId(int value, string code, string fieldName)
    {
        if (value <= 0)
        {
            throw new DomainException(code, $"El identificador '{fieldName}' debe ser mayor que cero.");
        }

        return value;
    }
}