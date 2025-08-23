using Microsoft.EntityFrameworkCore;
using SearchForge.Models;

namespace SearchForge.Data
{
    public class SearchForgeContext : DbContext
    {
        public SearchForgeContext(DbContextOptions<SearchForgeContext> options)
            : base(options)
        {
        }
        public DbSet<IndexConfig> IndexConfigs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IndexConfig>().ToTable("IndexConfigs");
            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\\mssqllocaldb;Database=SearchForge;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }
    }
}
