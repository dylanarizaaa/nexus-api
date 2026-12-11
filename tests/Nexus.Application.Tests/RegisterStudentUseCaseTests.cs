using Nexus.Application.Common.Exceptions;
using Nexus.Application.Students;
using Nexus.Domain.Common;
using Nexus.Domain.Students;
using NSubstitute;

namespace Nexus.Application.Tests;

public sealed class RegisterStudentUseCaseTests : UseCaseFixture
{
    private readonly RegisterStudentUseCase _useCase;

    public RegisterStudentUseCaseTests()
    {
        _useCase = new RegisterStudentUseCase(
            new RegisterStudentCommandValidator(), Students, Subjects, Programs, Reads, UnitOfWork, Time);
    }

    private static RegisterStudentCommand ValidCommand(params int[] subjectIds) =>
        new("Ana", "Pérez", "1012345678", "Ana@Example.com", 1, subjectIds);

    [Fact]
    public async Task Registers_student_with_selected_subjects_and_saves_once()
    {
        Student? added = null;
        Students.Add(Arg.Do<Student>(s => added = s));

        await _useCase.ExecuteAsync(ValidCommand(1, 3, 5), TestContext.Current.CancellationToken);

        added.ShouldNotBeNull();
        added.Email.Value.ShouldBe("ana@example.com");
        added.CreatedAt.ShouldBe(Now.UtcDateTime);
        added.Enrollments.Select(e => e.SubjectId).Order().ShouldBe([1, 3, 5]);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Registers_student_without_subjects()
    {
        Student? added = null;
        Students.Add(Arg.Do<Student>(s => added = s));

        await _useCase.ExecuteAsync(ValidCommand(), TestContext.Current.CancellationToken);

        added.ShouldNotBeNull().Enrollments.ShouldBeEmpty();
    }

    [Fact]
    public async Task Rejects_invalid_input_without_touching_persistence()
    {
        var command = new RegisterStudentCommand("", "Pérez", "1", "no-es-correo", 0, [0]);

        var exception = await Should.ThrowAsync<ValidationFailedException>(() =>
            _useCase.ExecuteAsync(command, TestContext.Current.CancellationToken));

        exception.Errors.Keys.ShouldBe(
            ["FirstName", "DocumentNumber", "Email", "CreditProgramId", "SubjectIds[0]"],
            ignoreOrder: true);
        Students.ReceivedCalls().ShouldBeEmpty();
        UnitOfWork.ReceivedCalls().ShouldBeEmpty();
    }

    [Fact]
    public async Task Rejects_unknown_credit_program()
    {
        var command = ValidCommand() with { CreditProgramId = 99 };

        var exception = await Should.ThrowAsync<ValidationFailedException>(() =>
            _useCase.ExecuteAsync(command, TestContext.Current.CancellationToken));

        exception.Errors.Keys.ShouldBe(["CreditProgramId"]);
    }

    [Fact]
    public async Task Rejects_unknown_subjects()
    {
        var exception = await Should.ThrowAsync<ValidationFailedException>(() =>
            _useCase.ExecuteAsync(ValidCommand(1, 42), TestContext.Current.CancellationToken));

        exception.Errors["SubjectIds"].ShouldHaveSingleItem().ShouldContain("42");
        await UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Rejects_duplicated_email()
    {
        Students.EmailExistsAsync(Arg.Any<Email>(), null, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ConflictException>(() =>
            _useCase.ExecuteAsync(ValidCommand(), TestContext.Current.CancellationToken));
        Students.DidNotReceive().Add(Arg.Any<Student>());
    }

    [Fact]
    public async Task Rejects_duplicated_document_number()
    {
        Students.DocumentNumberExistsAsync("1012345678", null, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ConflictException>(() =>
            _useCase.ExecuteAsync(ValidCommand(), TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(new[] { 1, 3, 5, 7 }, StudentErrors.MaxSubjectsExceededCode)]
    [InlineData(new[] { 1, 2 }, StudentErrors.SameProfessorCode)]
    [InlineData(new[] { 3, 3 }, StudentErrors.DuplicateSubjectsCode)]
    public async Task Enforces_enrollment_rules_and_saves_nothing(int[] subjectIds, string expectedCode)
    {
        var exception = await Should.ThrowAsync<DomainException>(() =>
            _useCase.ExecuteAsync(ValidCommand(subjectIds), TestContext.Current.CancellationToken));

        exception.Code.ShouldBe(expectedCode);
        Students.DidNotReceive().Add(Arg.Any<Student>());
        await UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}