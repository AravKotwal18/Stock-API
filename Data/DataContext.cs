using System.Security.AccessControl;
using Microsoft.EntityFrameworkCore;
using StockApi.Model;
namespace StockApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Trade> Trades { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<PortfolioStock> PortfolioStocks { get; set; }
        public DbSet<PriceHistory> PriceHistorys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PortfolioStock>()
                .HasKey(ps => new { ps.PortfolioId, ps.StockId });
            modelBuilder.Entity<PortfolioStock>()
                .HasOne(p => p.Portfolio)
                .WithMany(ps => ps.portfolioStocks)
                .HasForeignKey(p => p.PortfolioId);
            modelBuilder.Entity<PortfolioStock>()
                .HasOne(s => s.Stock)
                .WithMany(ps => ps.PortfolioStock)
                .HasForeignKey(s => s.StockId);
        }
    }
}