using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SupplierGate.Api.Data;
using SupplierGate.Api.Endpoints;
using SupplierGate.Api.Scoring;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSingleton<ScoringService>();
builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseSqlite(
        services.GetRequiredService<IConfiguration>().GetConnectionString("Default")
        ?? throw new InvalidOperationException("Connection string 'Default' is not configured.")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapControlEndpoints();
app.MapSupplierEndpoints();

app.Run();

public partial class Program { }
