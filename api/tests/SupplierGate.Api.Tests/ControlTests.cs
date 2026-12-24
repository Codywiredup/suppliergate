using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace SupplierGate.Api.Tests;

public class ControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Get_controls_returns_200_with_every_id_and_name()
    {
        var response = await factory.CreateClient().GetAsync("/controls");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var controls = (await response.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray().ToList();
        Assert.Equal(
            ["3.1.1", "3.2.1", "3.3.1", "3.4.1", "3.5.3", "3.6.1", "3.8.9", "3.13.16", "3.14.1", "3.14.2"],
            controls.Select(c => c.GetProperty("id").GetString()!));
        Assert.All(controls, c => Assert.False(string.IsNullOrWhiteSpace(c.GetProperty("name").GetString())));
    }
}
