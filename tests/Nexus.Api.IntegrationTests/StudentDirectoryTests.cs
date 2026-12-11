using System.Net;
using System.Net.Http.Json;
using Nexus.Application.Common.Pagination;
using Nexus.Application.Students;

namespace Nexus.Api.IntegrationTests;

/// <summary>
/// Escenario compartido con su propia base de datos, sembrado una sola vez para que los resultados sean exactos.
/// </summary>
public sealed class StudentDirectoryScenario : IAsyncLifetime
{
    public NexusApiFactory Factory { get; } = new();

    public StudentDetailsDto Ana { get; private set; } = null!;

    public StudentDetailsDto Luis { get; private set; } = null!;

    public StudentDetailsDto Sofia { get; private set; } = null!;

    public StudentDetailsDto Pedro { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var client = Factory.CreateClient();
        Ana = await client.RegisterAsync("Ana", "Pérez", 1, 3, 5);
        Luis = await client.RegisterAsync("Luis", "Gómez", 1, 4, 6);
        Sofia = await client.RegisterAsync("Sofía", "Vargas", 3, 7);
        Pedro = await client.RegisterAsync("Pedro", "Rojas", 2, 9);
    }

    public async ValueTask DisposeAsync() => await Factory.DisposeAsync();
}

/// <summary>Reglas 8 y 9: consulta de registros de otros estudiantes y compañeros de clase.</summary>
public sealed class StudentDirectoryTests(StudentDirectoryScenario scenario) : IClassFixture<StudentDirectoryScenario>
{
    private readonly HttpClient _client = scenario.Factory.CreateClient();
    private readonly StudentDetailsDto _ana = scenario.Ana;
    private readonly StudentDetailsDto _luis = scenario.Luis;
    private readonly StudentDetailsDto _sofia = scenario.Sofia;
    private readonly StudentDetailsDto _pedro = scenario.Pedro;

    private CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Classmates_lists_only_the_names_of_students_sharing_each_class()
    {
        var response = await _client.GetAsync($"/api/students/{_ana.Id}/classmates", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var result = (await response.Content.ReadFromJsonAsync<StudentClassmatesDto>(Ct))!;
        result.StudentName.ShouldBe("Ana Pérez");
        result.Classes.Count.ShouldBe(3);
        result.Classes.Single(c => c.SubjectId == 1).Classmates.ShouldBe(["Luis Gómez"]);
        result.Classes.Single(c => c.SubjectId == 3).Classmates.ShouldBe(["Sofía Vargas"]);
        result.Classes.Single(c => c.SubjectId == 5).Classmates.ShouldBeEmpty();
    }

    [Fact]
    public async Task Classmates_response_does_not_expose_personal_data_of_other_students()
    {
        var json = await _client.GetStringAsync($"/api/students/{_ana.Id}/classmates", Ct);

        json.ShouldNotContain(_luis.Email);
        json.ShouldNotContain(_luis.DocumentNumber);
        json.ShouldNotContain("\"email\"");
    }

    [Fact]
    public async Task Classmates_of_unknown_student_returns_404()
    {
        (await _client.GetAsync("/api/students/999999/classmates", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Any_student_can_see_the_registrations_of_the_others_without_personal_data()
    {
        var response = await _client.GetAsync("/api/students?page=1&pageSize=50", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var json = await response.Content.ReadAsStringAsync(Ct);
        json.ShouldNotContain("\"email\"");
        json.ShouldNotContain("\"documentNumber\"");

        var page = (await response.Content.ReadFromJsonAsync<PagedResult<StudentRegistrationDto>>(Ct))!;
        page.TotalCount.ShouldBe(4);
        var luis = page.Items.Single(s => s.Id == _luis.Id);
        luis.FullName.ShouldBe("Luis Gómez");
        luis.ProgramName.ShouldNotBeNullOrWhiteSpace();
        luis.Subjects.Select(s => s.Code).ShouldBe(["ING201", "MAT101", "PRG201"], ignoreOrder: true);
        luis.TotalCredits.ShouldBe(9);
        page.Items.Single(s => s.Id == _pedro.Id).TotalCredits.ShouldBe(6);
    }

    [Fact]
    public async Task Registrations_are_paginated_and_searchable()
    {
        var firstPage = await _client.GetFromJsonAsync<PagedResult<StudentRegistrationDto>>("/api/students?page=1&pageSize=3", Ct);
        var secondPage = await _client.GetFromJsonAsync<PagedResult<StudentRegistrationDto>>("/api/students?page=2&pageSize=3", Ct);
        var search = await _client.GetFromJsonAsync<PagedResult<StudentRegistrationDto>>("/api/students?search=Vargas", Ct);
        var invalid = await _client.GetAsync("/api/students?pageSize=500", Ct);

        firstPage!.Items.Count.ShouldBe(3);
        firstPage.TotalPages.ShouldBe(2);
        secondPage!.Items.ShouldHaveSingleItem();
        firstPage.Items.Concat(secondPage.Items).Select(s => s.Id).Distinct().Count().ShouldBe(4);
        search!.Items.ShouldHaveSingleItem().Id.ShouldBe(_sofia.Id);
        invalid.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}