using Nexus.Application.Common.Exceptions;
using Nexus.Application.Enrollments;
using Nexus.Domain.Common;
using Nexus.Domain.Students;
using NSubstitute;

namespace Nexus.Application.Tests;

public sealed class EnrollmentUseCasesTests : UseCaseFixture
{
    private readonly Student _student = Student.Register("Ana", "Pérez", "1012345678", Email.Create("ana@example.com"), 1, Now.UtcDateTime);

    public EnrollmentUseCasesTests()
    {
        Students.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(_student);
    }

    [Fact]
    public async Task SelectSubjects_replaces_selection_and_saves()
    {
        _student.ReplaceSubjects([Subject(1), Subject(3)], Now.UtcDateTime);
        Time.Advance(TimeSpan.FromHours(1));
        var useCase = new SelectSubjectsUseCase(new SelectSubjectsCommandValidator(), Students, Subjects, Reads, UnitOfWork, Time);

        await useCase.ExecuteAsync(new SelectSubjectsCommand(7, [2, 3, 9]), TestContext.Current.CancellationToken);

        _student.Enrollments.Select(e => e.SubjectId).Order().ShouldBe([2, 3, 9]);
        _student.UpdatedAt.ShouldBe(Now.UtcDateTime.AddHours(1));
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SelectSubjects_requires_the_list_of_subjects()
    {
        var useCase = new SelectSubjectsUseCase(new SelectSubjectsCommandValidator(), Students, Subjects, Reads, UnitOfWork, Time);

        await Should.ThrowAsync<ValidationFailedException>(() =>
            useCase.ExecuteAsync(new SelectSubjectsCommand(7, null), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SelectSubjects_for_unknown_student_is_not_found()
    {
        var useCase = new SelectSubjectsUseCase(new SelectSubjectsCommandValidator(), Students, Subjects, Reads, UnitOfWork, Time);

        await Should.ThrowAsync<NotFoundException>(() =>
            useCase.ExecuteAsync(new SelectSubjectsCommand(99, [1]), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task EnrollInSubject_adds_subject()
    {
        var useCase = new EnrollInSubjectUseCase(Students, Subjects, Reads, UnitOfWork, Time);

        await useCase.ExecuteAsync(7, 5, TestContext.Current.CancellationToken);

        _student.IsEnrolledIn(5).ShouldBeTrue();
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task EnrollInSubject_with_unknown_subject_is_not_found()
    {
        var useCase = new EnrollInSubjectUseCase(Students, Subjects, Reads, UnitOfWork, Time);

        await Should.ThrowAsync<NotFoundException>(() => useCase.ExecuteAsync(7, 42, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task EnrollInSubject_with_same_professor_violates_business_rule()
    {
        _student.EnrollIn(Subject(9), Now.UtcDateTime);
        var useCase = new EnrollInSubjectUseCase(Students, Subjects, Reads, UnitOfWork, Time);

        var exception = await Should.ThrowAsync<DomainException>(() => useCase.ExecuteAsync(7, 10, TestContext.Current.CancellationToken));

        exception.Code.ShouldBe(StudentErrors.SameProfessorCode);
        await UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DropSubject_removes_subject()
    {
        _student.EnrollIn(Subject(1), Now.UtcDateTime);
        var useCase = new DropSubjectUseCase(Students, Reads, UnitOfWork, Time);

        await useCase.ExecuteAsync(7, 1, TestContext.Current.CancellationToken);

        _student.Enrollments.ShouldBeEmpty();
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DropSubject_not_enrolled_is_not_found()
    {
        var useCase = new DropSubjectUseCase(Students, Reads, UnitOfWork, Time);

        await Should.ThrowAsync<NotFoundException>(() => useCase.ExecuteAsync(7, 1, TestContext.Current.CancellationToken));
    }
}