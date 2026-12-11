using System.Net;
using System.Net.Http.Json;
using Nexus.Application.Students;
using Nexus.Domain.Students;

namespace Nexus.Api.IntegrationTests;

/// <summary>Regla 1 (CRUD del registro en línea) y reglas 2, 4, 5 y 7 vistas desde HTTP.</summary>
public sealed class StudentRegistrationTests(NexusApiFactory factory) : IClassFixture<NexusApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();
    private CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Register_with_three_subjects_returns_201_with_nine_credits()
    {
        var response = await _client.PostAsJsonAsync("/api/students", ApiClient.NewStudent("Ana", "Pérez", 1, 3, 5), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var student = (await response.Content.ReadFromJsonAsync<StudentDetailsDto>(Ct)).ShouldNotBeNull();
        response.Headers.Location!.AbsolutePath.ShouldBe($"/api/students/{student.Id}");
        student.Program.Id.ShouldBe(1);
        student.Subjects.Count.ShouldBe(3);
        student.Subjects.Select(s => s.Professor.Id).Distinct().Count().ShouldBe(3);
        student.TotalCredits.ShouldBe(9);
    }

    [Fact]
    public async Task Register_more_than_three_subjects_is_rejected_with_422()
    {
        var response = await _client.PostAsJsonAsync("/api/students", ApiClient.NewStudent("Luis", "Gómez", 1, 3, 5, 7), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        (await response.ReadJsonAsync()).GetProperty("code").GetString().ShouldBe(StudentErrors.MaxSubjectsExceededCode);
    }

    [Fact]
    public async Task Register_two_subjects_of_the_same_professor_is_rejected_with_422()
    {
        var response = await _client.PostAsJsonAsync("/api/students", ApiClient.NewStudent("Luis", "Gómez", 3, 4), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        (await response.ReadJsonAsync()).GetProperty("code").GetString().ShouldBe(StudentErrors.SameProfessorCode);
    }

    [Fact]
    public async Task Register_with_invalid_data_returns_400_with_errors_per_field()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/students",
            new { firstName = "", lastName = "Gómez", documentNumber = "12", email = "correo", creditProgramId = 0 },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("firstName", out _).ShouldBeTrue();
        errors.TryGetProperty("documentNumber", out _).ShouldBeTrue();
        errors.TryGetProperty("email", out _).ShouldBeTrue();
        errors.TryGetProperty("creditProgramId", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Register_with_unknown_subject_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/students", ApiClient.NewStudent("Luis", "Gómez", 1, 99), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("subjectIds", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Register_with_an_email_already_in_use_returns_409()
    {
        var existing = await _client.RegisterAsync("Ana", "Pérez");

        var response = await _client.PostAsJsonAsync(
            "/api/students",
            new { firstName = "Otra", lastName = "Persona", documentNumber = "DOC-99887766", email = existing.Email.ToUpperInvariant(), creditProgramId = 1 },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Get_returns_details_and_unknown_student_returns_404()
    {
        var created = await _client.RegisterAsync("Ana", "Pérez", 2);

        var student = await _client.GetFromJsonAsync<StudentDetailsDto>($"/api/students/{created.Id}", Ct);
        var missing = await _client.GetAsync("/api/students/999999", Ct);

        student.ShouldNotBeNull().FullName.ShouldBe("Ana Pérez");
        student.Subjects.ShouldHaveSingleItem().Code.ShouldBe("MAT102");
        missing.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_changes_the_profile()
    {
        var created = await _client.RegisterAsync("Ana", "Pérez");

        var response = await _client.PutAsJsonAsync(
            $"/api/students/{created.Id}",
            new { firstName = "Ana María", lastName = "Pérez Ruiz", documentNumber = created.DocumentNumber, email = created.Email, creditProgramId = 1 },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<StudentDetailsDto>(Ct))!.FullName.ShouldBe("Ana María Pérez Ruiz");
    }

    [Fact]
    public async Task Delete_removes_the_student_and_its_enrollments()
    {
        var created = await _client.RegisterAsync("Ana", "Pérez", 1, 3);

        var delete = await _client.DeleteAsync($"/api/students/{created.Id}", Ct);
        var get = await _client.GetAsync($"/api/students/{created.Id}", Ct);
        var deleteAgain = await _client.DeleteAsync($"/api/students/{created.Id}", Ct);

        delete.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        get.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        deleteAgain.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Select_subjects_replaces_selection_including_a_swap_with_the_same_professor()
    {
        var created = await _client.RegisterAsync("Ana", "Pérez", 1, 3, 5);

        // 3 → 4 es el mismo profesor y 5 → 7 cambia de profesor: la nueva selección es válida como conjunto.
        var response = await _client.PutAsJsonAsync($"/api/students/{created.Id}/subjects", new { subjectIds = new[] { 1, 4, 7 } }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Ct));
        var student = (await response.Content.ReadFromJsonAsync<StudentDetailsDto>(Ct))!;
        student.Subjects.Select(s => s.Id).Order().ShouldBe([1, 4, 7]);
        student.TotalCredits.ShouldBe(9);
    }

    [Fact]
    public async Task Select_subjects_with_invalid_selection_keeps_the_previous_one()
    {
        var created = await _client.RegisterAsync("Ana", "Pérez", 1, 3);

        var response = await _client.PutAsJsonAsync($"/api/students/{created.Id}/subjects", new { subjectIds = new[] { 5, 6 } }, Ct);
        var student = await _client.GetFromJsonAsync<StudentDetailsDto>($"/api/students/{created.Id}", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        student!.Subjects.Select(s => s.Id).Order().ShouldBe([1, 3]);
    }

    [Fact]
    public async Task Enroll_and_drop_single_subjects()
    {
        var created = await _client.RegisterAsync("Ana", "Pérez", 1, 3);

        var enrollSameProfessor = await _client.PostAsync($"/api/students/{created.Id}/subjects/2", null, Ct);
        var enroll = await _client.PostAsync($"/api/students/{created.Id}/subjects/9", null, Ct);
        var enrollFourth = await _client.PostAsync($"/api/students/{created.Id}/subjects/7", null, Ct);
        var drop = await _client.DeleteAsync($"/api/students/{created.Id}/subjects/1", Ct);
        var dropNotEnrolled = await _client.DeleteAsync($"/api/students/{created.Id}/subjects/1", Ct);
        var enrollUnknown = await _client.PostAsync($"/api/students/{created.Id}/subjects/99", null, Ct);

        enrollSameProfessor.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        enroll.StatusCode.ShouldBe(HttpStatusCode.OK);
        enrollFourth.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        drop.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await drop.Content.ReadFromJsonAsync<StudentDetailsDto>(Ct))!.Subjects.Select(s => s.Id).Order().ShouldBe([3, 9]);
        dropNotEnrolled.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        enrollUnknown.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}