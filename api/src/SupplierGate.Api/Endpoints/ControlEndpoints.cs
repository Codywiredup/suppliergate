using SupplierGate.Api.Scoring;

namespace SupplierGate.Api.Endpoints;

public static class ControlEndpoints
{
    public static void MapControlEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/controls", () => TypedResults.Ok(Controls.All));
    }
}
