using AzureVault.Model;
using Microsoft.EntityFrameworkCore;

namespace AzureVault.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<MasterApiKey>MasterApiKeys { get; set; }
    }
}
