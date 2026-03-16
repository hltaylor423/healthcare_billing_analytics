using Xunit;
using Microsoft.EntityFrameworkCore;
using api.Data;    
using api.Controllers;
using ingestion.Models;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

public class MetricsControllerTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        var db = new AppDbContext(options);

        // Seed test data
        db.BillingRecords.AddRange(new []
        {
            new BillingRecord { ProviderName = "Dr. A", ProcedureCode = "001", TotalServices = 10, AvgMedicarePayment = 100M, ProviderState = "OH" },
            new BillingRecord { ProviderName = "Dr. B", ProcedureCode = "002", TotalServices = 5, AvgMedicarePayment = 200M, ProviderState = "OH" },
            new BillingRecord { ProviderName = "Dr. C", ProcedureCode = "003", TotalServices = 15, AvgMedicarePayment = 150M, ProviderState = "CA" }
        });
        db.SaveChanges();

        return db;
    }

    [Fact]
    public async Task TopProcedures_ReturnsCorrectData()
    {
        // Arrange
        var db = GetInMemoryDb();
        var controller = new MetricsController(db);

        // Act
        var result = await controller.GetTopProcedures() as OkObjectResult;
        var data = result.Value as IEnumerable<object>;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode); // HTTP 200
        Assert.NotNull(data);
        Assert.True(data.Any());
    }

    [Fact]
    public async Task PaymentByState_ReturnsCorrectData()
    {
        var db = GetInMemoryDb();
        var controller = new MetricsController(db);

        var result = await controller.GetPaymentByState() as OkObjectResult;
        var data = result.Value as IEnumerable<object>;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(data);
        Assert.True(data.Any());
    }

    [Fact]
    public async Task TopProviders_ReturnsCorrectData()
    {
        var db = GetInMemoryDb();
        var controller = new MetricsController(db);

        var result = await controller.GetTopProviders() as OkObjectResult;
        var data = result.Value as IEnumerable<object>;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(data);
        Assert.True(data.Any());
    }

    [Fact]
    public async Task MostExpensiveProcedures_ReturnsCorrectData()
    {
        var db = GetInMemoryDb();
        var controller = new MetricsController(db);

        var result = await controller.GetMostExpensiveProcedures() as OkObjectResult;
        var data = result.Value as IEnumerable<object>;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(data);
        Assert.True(data.Any());
    }
}