using Nexus.Application.Common.Exceptions;
using Nexus.Application.Students;
using Nexus.Domain.Students;
using NSubstitute;

namespace Nexus.Application.Tests;

public sealed class StudentUseCasesTests : UseCaseFixture
{
    private readonly Student _student = Student.Register("Ana", "Pérez", "1012345678", Email.Create("ana@example.com"), 1, Now.UtcDateTime);

    public StudentUseCasesTests()
    {
        Students.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(_student);
    }

    private UpdateStudentUseCase UpdateUseCase() =>
        new(new UpdateStudentCommandValidator(), Students, Programs, Reads, UnitOfWork, Time);

    [Fact]
    public async Task UpdateStudent_changes_profile_and_saves()
    {
        await UpdateUseCase().ExecuteAsync(
            new UpdateStudentCommand(7, "Ana María", "Pérez Gómez", "1012345678", "ana.maria@example.com", 1),
            TestContext.Current.CancellationToken);

        _student.FullName.ShouldBe("Ana María Pérez Gómez");
        _student.Email.Value.ShouldBe("ana.maria@example.com");
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateStudent_checks_uniqueness_excluding_the_student_itself()
    {
        await UpdateUseCase().ExecuteAsync(
            new UpdateStudentCommand(7, "Ana", "Pérez", "1012345678", "ana@example.com", 1),
            TestContext.Current.CancellationToken);

        await Students.Received(1).EmailExistsAsync(Email.Create("ana@example.com"), _student.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateStudent_rejects_email_of_another_student()
    {
        Students.EmailExistsAsync(Arg.Any<Email>(), Arg.Any<int?>(), Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ConflictException>(() => UpdateUseCase().ExecuteAsync(
            new UpdateStudentCommand(7, "Ana", "Pérez", "1012345678", "luis@example.com", 1),
            TestContext.Current.CancellationToken));
        await UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateStudent_unknown_student_is_not_found()
    {
        await Should.ThrowAsync<NotFoundException>(() => UpdateUseCase().ExecuteAsync(
            new UpdateStudentCommand(99, "Ana", "Pérez", "1012345678", "ana@example.com", 1),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DeleteStudent_removes_and_saves()
    {
        await new DeleteStudentUseCase(Students, UnitOfWork).ExecuteAsync(7, TestContext.Current.CancellationToken);

        Students.Received(1).Remove(_student);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteStudent_unknown_student_is_not_found()
    {
        await Should.ThrowAsync<NotFoundException>(() =>
            new DeleteStudentUseCase(Students, UnitOfWork).ExecuteAsync(99, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetStudent_unknown_student_is_not_found()
    {
        Reads.GetDetailsAsync(99, Arg.Any<CancellationToken>()).Returns((StudentDetailsDto?)null);

        await Should.ThrowAsync<NotFoundException>(() =>
            new GetStudentUseCase(Reads).ExecuteAsync(99, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetClassmates_unknown_student_is_not_found()
    {
        Reads.GetClassmatesAsync(99, Arg.Any<CancellationToken>()).Returns((StudentClassmatesDto?)null);

        await Should.ThrowAsync<NotFoundException>(() =>
            new GetClassmatesUseCase(Reads).ExecuteAsync(99, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task ListRegistrations_validates_paging(int page, int pageSize)
    {
        var useCase = new ListStudentRegistrationsUseCase(new ListStudentRegistrationsQueryValidator(), Reads);

        await Should.ThrowAsync<ValidationFailedException>(() =>
            useCase.ExecuteAsync(new ListStudentRegistrationsQuery(page, pageSize), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ListRegistrations_trims_the_search_term()
    {
        var useCase = new ListStudentRegistrationsUseCase(new ListStudentRegistrationsQueryValidator(), Reads);

        await useCase.ExecuteAsync(new ListStudentRegistrationsQuery(1, 10, "  Ana "), TestContext.Current.CancellationToken);

        await Reads.Received(1).ListRegistrationsAsync(new ListStudentRegistrationsQuery(1, 10, "Ana"), Arg.Any<CancellationToken>());
    }
}