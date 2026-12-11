using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Nexus.Application.Students;

namespace Nexus.Api.IntegrationTests;

/// <summary>Atajos HTTP para que las pruebas se lean como escenarios del requerimiento.</summary>
internal static class ApiClient
{
    public static async Task<StudentDetailsDto> RegisterAsync(this HttpClient client, string firstName, string lastName, params int[] subjectIds)
    {
        var response = await client.PostAsJsonAsync("/api/students", NewStudent(firstName, lastName, subjectIds), TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        return (await response.Content.ReadFromJsonAsync<StudentDetailsDto>(TestContext.Current.CancellationToken))!;
    }

    public static object NewStudent(string firstName, string lastName, params int[] subjectIds)
    {
        var unique = Guid.NewGuid().ToString("N")[..10];
        return new
        {
            firstName,
            lastName,
            documentNumber = $"DOC-{unique}",
            email = $"{firstName}.{unique}@example.com".ToLowerInvariant(),
            creditProgramId = 1,
            subjectIds,
        };
    }

    public static async Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
}