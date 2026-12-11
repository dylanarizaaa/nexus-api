using Microsoft.Extensions.Time.Testing;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;
using Nexus.Domain.Academics;
using NSubstitute;

namespace Nexus.Application.Tests;

/// <summary>Dobles de prueba de los puertos de salida compartidos por las pruebas de casos de uso.</summary>
public abstract class UseCaseFixture
{
    protected static readonly DateTimeOffset Now = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    protected UseCaseFixture()
    {
        Programs.ExistsAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        Subjects.GetByIdsAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<IReadOnlyCollection<int>>()
                .Where(id => id is >= 1 and <= AcademicRules.TotalSubjects)
                .Select(Subject)
                .ToList());

        Subjects.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<int>() is var id and >= 1 and <= AcademicRules.TotalSubjects ? Subject(id) : null);

        Reads.GetDetailsAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(call => Details(call.Arg<int>()));
    }

    protected IStudentRepository Students { get; } = Substitute.For<IStudentRepository>();

    protected ISubjectRepository Subjects { get; } = Substitute.For<ISubjectRepository>();

    protected ICreditProgramRepository Programs { get; } = Substitute.For<ICreditProgramRepository>();

    protected IStudentReadRepository Reads { get; } = Substitute.For<IStudentReadRepository>();

    protected IUnitOfWork UnitOfWork { get; } = Substitute.For<IUnitOfWork>();

    protected FakeTimeProvider Time { get; } = new(Now);

    /// <summary>Materia N la dicta el profesor (N + 1) / 2, igual que en los datos sembrados.</summary>
    protected static Subject Subject(int id) => new(id, $"SUB{id:000}", $"Materia {id}", (id + 1) / 2);

    private static StudentDetailsDto Details(int id) =>
        new(id, "Ana", "Pérez", "Ana Pérez", "1012345678", "ana@example.com", new CreditProgramSummaryDto(1, "Programa"), [], 0, Now.UtcDateTime, Now.UtcDateTime);
}