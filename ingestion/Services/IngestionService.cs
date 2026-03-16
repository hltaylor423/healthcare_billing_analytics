using ingestion.Data;
using ingestion.Models;

namespace ingestion.Services;

public class IngestionService
{
    private readonly CmsApiClient _apiClient;
    private readonly DataCleaner _cleaner;
    private readonly AppDbContext _db;

    public IngestionService(
        CmsApiClient apiClient,
        DataCleaner cleaner,
        AppDbContext db)
    {
        _apiClient = apiClient;
        _cleaner = cleaner;
        _db = db;
    }

    public async Task RunAsync()
    {
        Console.WriteLine("Downloading CMS data...");

        List<CmsRecord> records = await _apiClient.GetRecords();

        List<BillingRecord> cleaned = new();

        foreach (var record in records)
        {
            cleaned.Add(_cleaner.Clean(record));
            Console.WriteLine(_cleaner.Clean(record));
        }

        _db.BillingRecords.AddRange(cleaned);

        await _db.SaveChangesAsync();

        Console.WriteLine($"Saved {cleaned.Count} records.");
    }
}