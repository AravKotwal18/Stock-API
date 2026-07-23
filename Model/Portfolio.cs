using System;
namespace StockApi.Model
{
    public class Portfolio
    {
        public int Id { get; set; }
        public required string OwnerName { get; set; }
        public float TotalValue { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<PortfolioStock> portfolioStocks { get; set; } = new List<PortfolioStock>();
    }
}