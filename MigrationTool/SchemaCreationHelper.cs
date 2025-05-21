using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace MigrationTool.Tools;

public class SchemaCreationHelper
{
    private readonly IConfiguration _config;

    public SchemaCreationHelper()
    {
        var basePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..",
            "AtosEvidenFlags.Presentation"
        );

        _config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    public DbContextOptions<ApplicationDbContext> GetDbContextOptions()
    {
        var connectionString = _config.GetConnectionString("DefaultConnection");
        return new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)))
            .Options;
    }

    public async Task<bool> CreateSchemaAsync()
    {
        var options = GetDbContextOptions();

        using var db = new ApplicationDbContext(options);

        Console.WriteLine("This will delete the existing database and create a new schema.");
        Console.Write("Are you sure? (y/n): ");
        var confirmation = Console.ReadLine();

        if (confirmation?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Operation cancelled.");
            return false;
        }

        Console.WriteLine("Deleting existing database (if it exists)...");
        await db.Database.EnsureDeletedAsync();

        Console.WriteLine("Creating new schema from DbContext model...");
        await db.Database.EnsureCreatedAsync();

        Console.WriteLine("Schema created successfully.");

        return true;
    }

    public ApplicationDbContext CreateDbContext()
    {
        return new ApplicationDbContext(GetDbContextOptions());
    }
}
