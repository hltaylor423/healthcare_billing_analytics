using Xunit;
using ingestion.Models;
using ingestion.Services;

public class DataCleaningTests
{
    [Fact]
    public void CleanRecord_ShouldMapFieldsCorrectly()
    {
        var rawRecord = new CmsRecord
        {
            ProviderLastName = " Dr. Smith ",
            HcpcsCode = "99213",
            LineServiceCount = "10",
            AvgMedicarePayment = "180.9",
            ProviderState = "OH"
        };

        var service = new DataCleaner();
        var cleaned = service.Clean(rawRecord);

        Assert.Equal("Dr. Smith", cleaned.ProviderName);
        Assert.Equal("99213", cleaned.ProcedureCode);
        Assert.Equal("OH", cleaned.ProviderState);
        Assert.Equal(10, cleaned.TotalServices);
        Assert.Equal(180.90M, cleaned.AvgMedicarePayment);
    }
}