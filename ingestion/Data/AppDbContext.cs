using Microsoft.EntityFrameworkCore;
using ingestion.Models;

namespace ingestion.Data;

public class AppDbContext : DbContext
{
    public DbSet<BillingRecord> BillingRecords { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}