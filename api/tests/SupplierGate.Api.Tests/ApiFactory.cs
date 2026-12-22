using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SupplierGate.Api.Tests;

/// <summary>Runs the API in Development against a temporary SQLite file, never the dev database.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"suppliergate-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        // Pooling is off so the file is released and can be deleted afterwards.
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={_databasePath};Pooling=False");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        foreach (var suffix in new[] { "", "-shm", "-wal" })
        {
            File.Delete(_databasePath + suffix);
        }
        GC.SuppressFinalize(this);
    }
}
