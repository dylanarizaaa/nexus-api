using Nexus.Domain.Academics;
using Nexus.Domain.Common;
using Nexus.Domain.Students;
using static Nexus.Domain.Tests.TestCatalog;

namespace Nexus.Domain.Tests;

public sealed class StudentTests
{
    [Fact]
    public void Register_creates_student_in_program_without_subjects()
    {
        var student = Student.Register("  Ana ", " Pérez ", " 1012345678 ", Email.Create("Ana@Example.com"), 1, Now);

        student.FirstName.ShouldBe("Ana");
        student.LastName.ShouldBe("Pérez");
        student.FullName.ShouldBe("Ana Pérez");
        student.DocumentNumber.ShouldBe("1012345678");
        student.Email.Value.ShouldBe("ana@example.com");
        student.CreditProgramId.ShouldBe(1);
        student.CreatedAt.ShouldBe(Now);
        student.Enrollments.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("", "Pérez", "1012345678", 1, StudentErrors.InvalidNameCode)]
    [InlineData("Ana", " ", "1012345678", 1, StudentErrors.InvalidNameCode)]
    [InlineData("Ana", "Pérez", "", 1, StudentErrors.InvalidDocumentCode)]
    [InlineData("Ana", "Pérez", "1012345678", 0, StudentErrors.InvalidProgramCode)]
    public void Register_rejects_invalid_profile(string firstName, string lastName, string document, int programId, string expectedCode)
    {
        var exception = Should.Throw<DomainException>(() =>
            Student.Register(firstName, lastName, document, Email.Create("ana@example.com"), programId, Now));

        exception.Code.ShouldBe(expectedCode);
    }

    [Fact]
    public void EnrollIn_adds_subject_and_remembers_its_professor()
    {
        var student = NewStudent();

        student.EnrollIn(Subject(3), Now.AddMinutes(5));

        var enrollment = student.Enrollments.ShouldHaveSingleItem();
        enrollment.SubjectId.ShouldBe(3);
        enrollment.ProfessorId.ShouldBe(2);
        student.UpdatedAt.ShouldBe(Now.AddMinutes(5));
    }

    [Fact]
    public void EnrollIn_allows_up_to_three_subjects_with_different_professors()
    {
        var student = NewStudent();

        student.EnrollIn(Subject(1), Now);
        student.EnrollIn(Subject(3), Now);
        student.EnrollIn(Subject(5), Now);

        student.Enrollments.Select(e => e.SubjectId).ShouldBe([1, 3, 5]);
    }

    [Fact]
    public void EnrollIn_rejects_a_fourth_subject()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3, 5), Now);

        var exception = Should.Throw<DomainException>(() => student.EnrollIn(Subject(7), Now));

        exception.Code.ShouldBe(StudentErrors.MaxSubjectsExceededCode);
        student.Enrollments.Count.ShouldBe(AcademicRules.MaxSubjectsPerStudent);
    }

    [Fact]
    public void EnrollIn_rejects_subject_taught_by_a_professor_the_student_already_has()
    {
        var student = NewStudent();
        student.EnrollIn(Subject(1), Now);

        var exception = Should.Throw<DomainException>(() => student.EnrollIn(Subject(2), Now));

        exception.Code.ShouldBe(StudentErrors.SameProfessorCode);
        student.Enrollments.ShouldHaveSingleItem();
    }

    [Fact]
    public void EnrollIn_rejects_the_same_subject_twice()
    {
        var student = NewStudent();
        student.EnrollIn(Subject(1), Now);

        Should.Throw<DomainException>(() => student.EnrollIn(Subject(1), Now))
            .Code.ShouldBe(StudentErrors.AlreadyEnrolledCode);
    }

    [Fact]
    public void ReplaceSubjects_replaces_the_whole_selection()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3, 5), Now);

        student.ReplaceSubjects(Subjects(3, 7, 9), Now.AddHours(1));

        student.Enrollments.Select(e => e.SubjectId).Order().ShouldBe([3, 7, 9]);
        student.UpdatedAt.ShouldBe(Now.AddHours(1));
    }

    [Fact]
    public void ReplaceSubjects_keeps_the_original_enrollment_date_of_subjects_that_stay()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3), Now);

        student.ReplaceSubjects(Subjects(1, 5), Now.AddDays(1));

        student.Enrollments.Single(e => e.SubjectId == 1).EnrolledAt.ShouldBe(Now);
        student.Enrollments.Single(e => e.SubjectId == 5).EnrolledAt.ShouldBe(Now.AddDays(1));
    }

    [Fact]
    public void ReplaceSubjects_allows_swapping_a_subject_for_another_of_the_same_professor()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3), Now);

        student.ReplaceSubjects(Subjects(2, 3), Now);

        student.Enrollments.Select(e => e.SubjectId).Order().ShouldBe([2, 3]);
    }

    [Fact]
    public void ReplaceSubjects_with_empty_selection_drops_all_subjects()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3), Now);

        student.ReplaceSubjects([], Now);

        student.Enrollments.ShouldBeEmpty();
    }

    [Fact]
    public void ReplaceSubjects_rejects_more_than_three_subjects()
    {
        var student = NewStudent();

        Should.Throw<DomainException>(() => student.ReplaceSubjects(Subjects(1, 3, 5, 7), Now))
            .Code.ShouldBe(StudentErrors.MaxSubjectsExceededCode);
        student.Enrollments.ShouldBeEmpty();
    }

    [Fact]
    public void ReplaceSubjects_rejects_two_subjects_of_the_same_professor()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3), Now);

        var exception = Should.Throw<DomainException>(() => student.ReplaceSubjects(Subjects(5, 9, 10), Now));

        exception.Code.ShouldBe(StudentErrors.SameProfessorCode);
        // Una selección inválida no modifica la selección anterior.
        student.Enrollments.Select(e => e.SubjectId).Order().ShouldBe([1, 3]);
    }

    [Fact]
    public void ReplaceSubjects_rejects_repeated_subjects()
    {
        var student = NewStudent();

        Should.Throw<DomainException>(() => student.ReplaceSubjects([Subject(1), Subject(1)], Now))
            .Code.ShouldBe(StudentErrors.DuplicateSubjectsCode);
    }

    [Fact]
    public void Unenroll_removes_the_subject()
    {
        var student = NewStudent();
        student.ReplaceSubjects(Subjects(1, 3), Now);

        student.Unenroll(1, Now);

        student.IsEnrolledIn(1).ShouldBeFalse();
        student.IsEnrolledIn(3).ShouldBeTrue();
    }

    [Fact]
    public void Unenroll_rejects_subject_not_enrolled()
    {
        var student = NewStudent();

        Should.Throw<DomainException>(() => student.Unenroll(1, Now))
            .Code.ShouldBe(StudentErrors.NotEnrolledCode);
    }

    [Fact]
    public void After_dropping_a_subject_its_professor_is_available_again()
    {
        var student = NewStudent();
        student.EnrollIn(Subject(1), Now);
        student.Unenroll(1, Now);

        student.EnrollIn(Subject(2), Now);

        student.Enrollments.ShouldHaveSingleItem().SubjectId.ShouldBe(2);
    }
}