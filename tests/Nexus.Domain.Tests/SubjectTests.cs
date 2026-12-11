using Nexus.Domain.Academics;
using Nexus.Domain.Common;

namespace Nexus.Domain.Tests;

public sealed class SubjectTests
{
    [Fact]
    public void Every_subject_is_worth_three_credits()
    {
        var subject = new Subject(1, "mat101", "Cálculo Diferencial", professorId: 1);

        subject.Credits.ShouldBe(AcademicRules.CreditsPerSubject);
        subject.Credits.ShouldBe(3);
        subject.Code.ShouldBe("MAT101");
    }

    [Fact]
    public void Max_credits_per_student_is_nine()
    {
        AcademicRules.MaxCreditsPerStudent.ShouldBe(9);
    }

    [Fact]
    public void Subject_requires_a_professor()
    {
        Should.Throw<DomainException>(() => new Subject(1, "MAT101", "Cálculo", professorId: 0));
    }
}