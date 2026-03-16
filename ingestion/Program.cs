using ingestion.Data;
using ingestion.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // PostgreSQL connection — adjust username/password if needed
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                $"Host={Environment.GetEnvironmentVariable("API_DB_HOST")};Port={Environment.GetEnvironmentVariable("API_DB_PORT")};Database={Environment.GetEnvironmentVariable("API_DB_NAME")};Username={Environment.GetEnvironmentVariable("API_DB_USER")};Password={Environment.GetEnvironmentVariable("API_DB_PASSWORD")}"
            ));

        // HttpClient for API calls
        services.AddHttpClient();

        // Register services
        services.AddScoped<CmsApiClient>();
        services.AddScoped<DataCleaner>();
        services.AddScoped<IngestionService>();
    })
    .Build();

using var scope = host.Services.CreateScope();

// Ensure database tables exist
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
Console.WriteLine("Ensuring database tables exist...");
await db.Database.EnsureCreatedAsync();

// Run ingestion service
var ingestion = scope.ServiceProvider.GetRequiredService<IngestionService>();
await ingestion.RunAsync();

Console.WriteLine("Ingestion complete!");