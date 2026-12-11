using System.Net.Http.Json;
using Nexus.Application.Catalog;
using Nexus.Domain.Academics;

namespace Nexus.Api.IntegrationTests;

public sealed class CatalogEndpointsTests(NexusApiFactory factory) : IClassFixture<NexusApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task There_are_ten_subjects_worth_three_credits_each()
    {
        var subjects = await _client.GetFromJsonAsync<List<SubjectDto>>("/api/subjects", TestContext.Current.CancellationToken);

        subjects.ShouldNotBeNull().Count.ShouldBe(AcademicRules.TotalSubjects);
        subjects.ShouldAllBe(s => s.Credits == 3);
        subjects.Select(s => s.Code).Distinct().Count().ShouldBe(10);
    }

    [Fact]
    public async Task There_are_five_professors_teaching_two_subjects_each()
    {
        var professors = await _client.GetFromJsonAsync<List<ProfessorDto>>("/api/professors", TestContext.Current.CancellationToken);

        professors.ShouldNotBeNull().Count.ShouldBe(AcademicRules.TotalProfessors);
        professors.ShouldAllBe(p => p.Subjects.Count == AcademicRules.SubjectsPerProfessor);
        professors.SelectMany(p => p.Subjects).Select(s => s.Id).Distinct().Count().ShouldBe(10);
    }

    [Fact]
    public async Task Credit_program_exposes_its_enrollment_rules()
    {
        var programs = await _client.GetFromJsonAsync<List<CreditProgramDto>>("/api/programs", TestContext.Current.CancellationToken);

        var program = programs.ShouldNotBeNull().ShouldHaveSingleItem();
        program.CreditsPerSubject.ShouldBe(3);
        program.MaxSubjectsPerStudent.ShouldBe(3);
        program.MaxCreditsPerStudent.ShouldBe(9);
    }

    [Fact]
    public async Task Health_and_openapi_are_available()
    {
        (await _client.GetStringAsync("/health", TestContext.Current.CancellationToken)).ShouldBe("Healthy");
        (await _client.GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken)).ShouldContain("/api/students/{id}/classmates");
    }
}