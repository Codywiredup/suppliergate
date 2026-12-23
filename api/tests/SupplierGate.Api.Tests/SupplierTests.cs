using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SupplierGate.Api.Data;

namespace SupplierGate.Api.Tests;

public class SupplierTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_supplier_returns_201_and_can_be_read_back()
    {
        var before = DateTime.UtcNow;
        var response = await _client.PostAsJsonAsync(
            "/suppliers", new { name = " Acme ", contactEmail = "security@acme.example" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadJson(response);
        Assert.Equal($"/suppliers/{created.GetProperty("id").GetGuid()}", response.Headers.Location?.ToString());

        var getResponse = await _client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var supplier = await ReadJson(getResponse);
        Assert.Equal("Acme", supplier.GetProperty("name").GetString());
        Assert.Equal("security@acme.example", supplier.GetProperty("contactEmail").GetString());
        var createdAt = supplier.GetProperty("createdAt").GetDateTime();
        Assert.Equal(DateTimeKind.Utc, createdAt.Kind);
        Assert.InRange(createdAt, before, DateTime.UtcNow);
        Assert.Equal(0, supplier.GetProperty("assessments").GetArrayLength());
    }

    [Theory]
    [InlineData("""{ "contactEmail": "a@acme.example" }""", "Name")]
    [InlineData("""{ "name": "   ", "contactEmail": "a@acme.example" }""", "Name")]
    [InlineData("""{ "name": "Acme" }""", "ContactEmail")]
    [InlineData("""{ "name": "Acme", "contactEmail": "not-an-email" }""", "ContactEmail")]
    public async Task Post_invalid_supplier_returns_400_naming_the_field(string json, string field)
    {
        await AssertValidationError(await PostJson("/suppliers", json), field);
    }

    [Fact]
    public async Task Post_supplier_with_too_long_name_returns_400()
    {
        var response = await _client.PostAsJsonAsync(
            "/suppliers", new { name = new string('a', 201), contactEmail = "a@acme.example" });

        await AssertValidationError(response, "Name");
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("")]
    public async Task Post_supplier_with_unreadable_body_returns_400(string json)
    {
        var response = await PostJson("/suppliers", json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("7b0c4a52-3a55-4a0e-9d5b-0f6b1f3f2c11")]
    [InlineData("not-a-guid")]
    public async Task Get_unknown_supplier_returns_404(string id)
    {
        var response = await _client.GetAsync($"/suppliers/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_assessment_returns_201_and_can_be_read_back()
    {
        var supplierUrl = await CreateSupplier();

        var response = await _client.PostAsJsonAsync(
            $"{supplierUrl}/assessments", new { controlsMet = new[] { "3.1.1", " 3.2.1 ", "3.1.1" } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(supplierUrl, response.Headers.Location?.ToString());
        var created = await ReadJson(response);

        var supplier = await ReadJson(await _client.GetAsync(supplierUrl));
        var assessment = Assert.Single(supplier.GetProperty("assessments").EnumerateArray());
        Assert.Equal(created.GetProperty("id").GetGuid(), assessment.GetProperty("id").GetGuid());
        Assert.Equal(supplier.GetProperty("id").GetGuid(), assessment.GetProperty("supplierId").GetGuid());
        Assert.Equal(
            ["3.1.1", "3.2.1"],
            assessment.GetProperty("controlsMet").EnumerateArray().Select(c => c.GetString()!));
        Assert.Equal("Scored", assessment.GetProperty("status").GetString());
        Assert.Equal(20, assessment.GetProperty("score").GetInt32());
        Assert.Equal("High", assessment.GetProperty("riskLevel").GetString());
    }

    [Fact]
    public async Task Post_assessment_with_no_controls_met_returns_201()
    {
        var response = await PostJson($"{await CreateSupplier()}/assessments", """{ "controlsMet": [] }""");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var assessment = await ReadJson(response);
        Assert.Equal(0, assessment.GetProperty("score").GetInt32());
        Assert.Equal("High", assessment.GetProperty("riskLevel").GetString());
    }

    [Fact]
    public async Task Post_assessment_with_unknown_controls_returns_400_listing_them()
    {
        var supplierUrl = await CreateSupplier();

        var response = await PostJson(
            $"{supplierUrl}/assessments", """{ "controlsMet": ["3.1.1", "9.9.9", "3.1.2", "9.9.9"] }""");

        await AssertValidationError(response, "ControlsMet");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Unknown control IDs: 9.9.9, 3.1.2.", body);

        var supplier = await ReadJson(await _client.GetAsync(supplierUrl));
        Assert.Equal(0, supplier.GetProperty("assessments").GetArrayLength());
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "controlsMet": null }""")]
    [InlineData("""{ "controlsMet": ["3.1.1", " "] }""")]
    [InlineData("""{ "controlsMet": [null] }""")]
    public async Task Post_invalid_assessment_returns_400_naming_the_field(string json)
    {
        var response = await PostJson($"{await CreateSupplier()}/assessments", json);

        await AssertValidationError(response, "ControlsMet");
    }

    [Theory]
    [InlineData("7b0c4a52-3a55-4a0e-9d5b-0f6b1f3f2c11")]
    [InlineData("not-a-guid")]
    public async Task Post_assessment_for_unknown_supplier_returns_404(string id)
    {
        var response = await PostJson($"/suppliers/{id}/assessments", """{ "controlsMet": ["3.1.1"] }""");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Database_refuses_to_delete_a_supplier_that_has_assessments()
    {
        var supplierUrl = await CreateSupplier();
        var response = await PostJson($"{supplierUrl}/assessments", """{ "controlsMet": ["3.1.1"] }""");
        response.EnsureSuccessStatusCode();
        var supplierId = (await ReadJson(response)).GetProperty("supplierId").GetGuid();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // ExecuteDelete goes straight to SQL, so this checks the migration's foreign key, not EF's change tracker.
        var exception = await Assert.ThrowsAsync<SqliteException>(
            () => db.Suppliers.Where(s => s.Id == supplierId).ExecuteDeleteAsync());
        Assert.Contains("FOREIGN KEY constraint failed", exception.Message);
        Assert.Equal(1, await db.Assessments.CountAsync(a => a.SupplierId == supplierId));
    }

    private async Task<string> CreateSupplier()
    {
        var response = await _client.PostAsJsonAsync(
            "/suppliers", new { name = "Acme", contactEmail = "security@acme.example" });
        response.EnsureSuccessStatusCode();
        return response.Headers.Location!.ToString();
    }

    private Task<HttpResponseMessage> PostJson(string url, string json) =>
        _client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

    private static Task<JsonElement> ReadJson(HttpResponseMessage response) =>
        response.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task AssertValidationError(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await ReadJson(response)).GetProperty("errors");
        Assert.Contains(
            errors.EnumerateObject(),
            error => string.Equals(error.Name, field, StringComparison.OrdinalIgnoreCase));
    }
}
