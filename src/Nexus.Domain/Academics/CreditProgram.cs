using Nexus.Domain.Common;

namespace Nexus.Domain.Academics;

/// <summary>
/// Programa de créditos al que se adhiere el estudiante (regla 2).
/// </summary>
public sealed class CreditProgram
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    private CreditProgram()
    {
        // Requerido por EF Core.
    }

    public CreditProgram(int id, string name, string description)
    {
        Id = Guard.PositiveId(id, "program.invalid_id", "id");
        Name = Guard.RequiredText(name, NameMaxLength, "program.invalid_name", "nombre");
        Description = Guard.RequiredText(description, DescriptionMaxLength, "program.invalid_description", "descripción");
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;
}