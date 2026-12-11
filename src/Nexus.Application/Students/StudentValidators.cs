using FluentValidation;
using Nexus.Domain.Students;

namespace Nexus.Application.Students;

/// <summary>
/// Validaciones de forma de la entrada. Las reglas de negocio (máximo de materias, profesor repetido...)
/// viven en el dominio y se reportan como errores de negocio, no como errores de validación.
/// </summary>
internal static class StudentProfileRules
{
    // Letras (incluye tildes y ñ), espacios, apóstrofo, punto y guion.
    private const string NamePattern = @"^[\p{L}][\p{L}\s'.-]*$";
    private const string DocumentPattern = "^[A-Za-z0-9-]+$";

    public static void PersonName<T>(this IRuleBuilder<T, string> rule, string displayName) =>
        rule.NotEmpty().WithName(displayName)
            .MaximumLength(Student.NameMaxLength).WithName(displayName)
            .Matches(NamePattern).WithMessage($"'{displayName}' solo puede contener letras, espacios, apóstrofos, puntos o guiones.");

    public static void DocumentNumber<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithName("número de documento")
            .Length(5, Student.DocumentNumberMaxLength).WithName("número de documento")
            .Matches(DocumentPattern).WithMessage("'número de documento' solo puede contener letras, números o guiones.");

    public static void EmailAddress<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithName("correo electrónico")
            .Must(Email.IsValid).WithMessage("'correo electrónico' no tiene un formato válido.");

    public static void CreditProgram<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThan(0).WithMessage("Debes indicar un programa de créditos válido.");
}

public sealed class RegisterStudentCommandValidator : AbstractValidator<RegisterStudentCommand>
{
    public RegisterStudentCommandValidator()
    {
        RuleFor(x => x.FirstName).PersonName("nombres");
        RuleFor(x => x.LastName).PersonName("apellidos");
        RuleFor(x => x.DocumentNumber).DocumentNumber();
        RuleFor(x => x.Email).EmailAddress();
        RuleFor(x => x.CreditProgramId).CreditProgram();
        RuleForEach(x => x.SubjectIds)
            .GreaterThan(0).WithMessage("Los identificadores de materia deben ser mayores que cero.");
    }
}

public sealed class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
{
    public UpdateStudentCommandValidator()
    {
        RuleFor(x => x.FirstName).PersonName("nombres");
        RuleFor(x => x.LastName).PersonName("apellidos");
        RuleFor(x => x.DocumentNumber).DocumentNumber();
        RuleFor(x => x.Email).EmailAddress();
        RuleFor(x => x.CreditProgramId).CreditProgram();
    }
}

public sealed class ListStudentRegistrationsQueryValidator : AbstractValidator<ListStudentRegistrationsQuery>
{
    public ListStudentRegistrationsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithName("página");
        RuleFor(x => x.PageSize).InclusiveBetween(1, ListStudentRegistrationsQuery.MaxPageSize).WithName("tamaño de página");
        RuleFor(x => x.Search).MaximumLength(ListStudentRegistrationsQuery.SearchMaxLength).WithName("búsqueda");
    }
}