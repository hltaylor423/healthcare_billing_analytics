using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.Data;
using ingestion.Models;

namespace api.Controllers;

[ApiController]
[Route("api/metrics")]
public class MetricsController : ControllerBase
{
    private readonly AppDbContext _db;

    public MetricsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/metrics/top-procedures
    [HttpGet("top-procedures")]
    public async Task<IActionResult> GetTopProcedures()
    {
        var results = await _db.BillingRecords
            .GroupBy(r => r.ProcedureCode)
            .Select(g => new
            {
                ProcedureCode = g.Key,
                TotalServices = g.Sum(r => r.TotalServices)
            })
            .OrderByDescending(x => x.TotalServices)
            .Take(10)
            .ToListAsync();

        return Ok(results);
    }

    // GET api/metrics/payment-by-state
    [HttpGet("payment-by-state")]
    public async Task<IActionResult> GetPaymentByState()
    {
        var results = await _db.BillingRecords
            .GroupBy(r => r.ProviderState)
            .Select(g => new
            {
                State = g.Key,
                AvgMedicarePayment = g.Average(r => r.AvgMedicarePayment)
            })
            .OrderByDescending(x => x.AvgMedicarePayment)
            .ToListAsync();

        return Ok(results);
    }

    // GET api/metrics/top-providers
    [HttpGet("top-providers")]
    public async Task<IActionResult> GetTopProviders()
    {
        var results = await _db.BillingRecords
            .GroupBy(r => r.ProviderName)
            .Select(g => new
            {
                Provider = g.Key,
                TotalServices = g.Sum(r => r.TotalServices)
            })
            .OrderByDescending(x => x.TotalServices)
            .Take(10)
            .ToListAsync();

        return Ok(results);
    }

    // GET api/metrics/most-expensive-procedures
    [HttpGet("most-expensive-procedures")]
    public async Task<IActionResult> GetMostExpensiveProcedures()
    {
        var results = await _db.BillingRecords
            .GroupBy(r => r.ProcedureCode)
            .Select(g => new
            {
                ProcedureCode = g.Key,
                AvgSubmittedCharge = g.Average(r => r.AvgSubmittedCharge)
            })
            .OrderByDescending(x => x.AvgSubmittedCharge)
            .Take(10)
            .ToListAsync();

        return Ok(results);
    }
}