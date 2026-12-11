using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexus.Application.Common.Exceptions;
using Nexus.Application.Ports.Out;
using Nexus.Infrastructure.Persistence;

namespace Nexus.Api.IntegrationTests;

/// <summary>
/// Defensa en profundidad: las reglas 5 y 7 no pueden saltarse con peticiones simultáneas
/// (token de concurrencia optimista) ni escribiendo directamente en la base (restricciones).
/// </summary>
public sealed class ConcurrencyTests(NexusApiFactory factory) : IClassFixture<NexusApiFactory>
{
    [Fact]
    public async Task Concurrent_enrollments_cannot_exceed_three_subjects()
    {
        var ct = TestContext.Current.CancellationToken;
        var student = await factory.CreateClient().RegisterAsync("Ana", "Pérez", 1, 3);

        await using var first = factory.Services.CreateAsyncScope();
        await using var second = factory.Services.CreateAsyncScope();

        // Ambas "peticiones" leen al estudiante con 2 materias antes de que cualquiera guarde.
        var firstCopy = (await first.ServiceProvider.GetRequiredService<IStudentRepository>().GetByIdAsync(student.Id, ct))!;
        var secondCopy = (await second.ServiceProvider.GetRequiredService<IStudentRepository>().GetByIdAsync(student.Id, ct))!;
        var subjects = first.ServiceProvider.GetRequiredService<ISubjectRepository>();

        firstCopy.EnrollIn((await subjects.GetByIdAsync(5, ct))!, DateTime.UtcNow);
        secondCopy.EnrollIn((await subjects.GetByIdAsync(7, ct))!, DateTime.UtcNow.AddSeconds(1));

        await first.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct);
        await Should.ThrowAsync<ConflictException>(() =>
            second.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct));

        var details = await factory.Services.CreateAsyncScope().ServiceProvider
            .GetRequiredService<IStudentReadRepository>().GetDetailsAsync(student.Id, ct);
        details!.Subjects.Count.ShouldBe(3);
    }

    [Theory]
    [InlineData(10, 5)] // Materia 10 la dicta el profesor 5, que ya le da la materia 9 → UX_Enrollments_StudentId_ProfessorId
    [InlineData(3, 5)]  // La materia 3 no la dicta el profesor 5 → FK compuesta FK_Enrollments_Subjects
    public async Task Database_constraints_protect_the_professor_rule_even_bypassing_the_domain(int subjectId, int professorId)
    {
        var ct = TestContext.Current.CancellationToken;
        var student = await factory.CreateClient().RegisterAsync("Luis", "Gómez", 9);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<NexusDbContext>();

        await Should.ThrowAsync<DbException>(() => db.Database.ExecuteSqlAsync(
            $"INSERT INTO Enrollments (StudentId, SubjectId, ProfessorId, EnrolledAt) VALUES ({student.Id}, {subjectId}, {professorId}, {DateTime.UtcNow})",
            ct));
    }
}