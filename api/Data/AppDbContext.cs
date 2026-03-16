using Microsoft.EntityFrameworkCore;
using ingestion.Models; // reuse BillingRecord model from ingestion

namespace api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<BillingRecord> BillingRecords { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}