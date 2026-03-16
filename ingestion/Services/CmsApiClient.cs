using System.Text.Json;
using ingestion.Models;

namespace ingestion.Services;

public class CmsApiClient
{
    private readonly HttpClient _client;

    public CmsApiClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<List<CmsRecord>> GetRecords(int limit = 1000)
    {
        string url =
        $"https://data.cms.gov/data-api/v1/dataset/92396110-2aed-4d63-a6a2-5d6207d46a29/data?$limit={limit}";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Accept", "application/json");

        HttpResponseMessage response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        Console.WriteLine(json);

        List<CmsRecord>? records = JsonSerializer.Deserialize<List<CmsRecord>>(json);

        return records ?? new List<CmsRecord>();
    }
}