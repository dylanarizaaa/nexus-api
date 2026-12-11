using FluentValidation;

namespace Nexus.Application.Enrollments;

public sealed class SelectSubjectsCommandValidator : AbstractValidator<SelectSubjectsCommand>
{
    public SelectSubjectsCommandValidator()
    {
        RuleFor(x => x.SubjectIds)
            .NotNull().WithMessage("Debes enviar la lista de materias (puede estar vacía para retirar todas).");

        RuleForEach(x => x.SubjectIds)
            .GreaterThan(0).WithMessage("Los identificadores de materia deben ser mayores que cero.");
    }
}