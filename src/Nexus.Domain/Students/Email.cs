using System.Text.RegularExpressions;

namespace Nexus.Domain.Students;

/// <summary>
/// Objeto de valor para el correo electrónico del estudiante. Se normaliza a minúsculas
/// para que la unicidad no dependa de mayúsculas/minúsculas.
/// </summary>
/// <remarks>
/// Se implementa como clase (y no como <c>record</c>) para no sobrecargar el operador <c>==</c>:
/// así EF Core puede traducir comparaciones <c>student.Email == email</c> a SQL usando el conversor de valor.
/// </remarks>
public sealed partial class Email : IEquatable<Email>
{
    public const int MaxLength = 150;

    private Email(string value) => Value = value;

    public string Value { get; }

    public static bool IsValid(string? value)
    {
        var candidate = value?.Trim();
        return !string.IsNullOrEmpty(candidate)
            && candidate.Length <= MaxLength
            && EmailPattern().IsMatch(candidate);
    }

    public static Email Create(string? value)
    {
        if (!IsValid(value))
        {
            throw StudentErrors.InvalidEmail();
        }

        return new Email(value!.Trim().ToLowerInvariant());
    }

    public bool Equals(Email? other) => other is not null && Value == other.Value;

    public override bool Equals(object? obj) => obj is Email other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex EmailPattern();
}