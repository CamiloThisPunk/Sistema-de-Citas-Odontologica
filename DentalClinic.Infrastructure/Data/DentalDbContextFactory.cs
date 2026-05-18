using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DentalClinic.Infrastructure.Data;

/// <summary>
/// Provides a DentalDbContext instance at design-time (dotnet ef migrations add …)
/// without needing the full ASP.NET Core host to be running.
/// Reads the connection string from the environment variable
/// DENTAL_CONNECTION_STRING, or falls back to a local SQLite file.
/// </summary>
public class DentalDbContextFactory : IDesignTimeDbContextFactory<DentalDbContext>
{
    public DentalDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("DENTAL_CONNECTION_STRING")
            ?? "Data Source=DentalClinic.db";

        var optionsBuilder = new DbContextOptionsBuilder<DentalDbContext>();
        optionsBuilder.UseSqlite(connectionString);

        return new DentalDbContext(optionsBuilder.Options);
    }
}
