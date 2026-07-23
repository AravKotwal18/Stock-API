using System;
namespace StockApi.Model
{
    public class Stock
    {
        public int Id { get; set; }
        public required string Symbol { get; set; }
        public float CurrentPrice { get; set; }
        public float MarketCap { get; set; }
        public int CompanyId { get; set; }
        public required string Exchange { get; set; }
        public Company? Company { get; set; }
        public ICollection<PriceHistory> PriceHistory { get; set; } = new List<PriceHistory>();
        public ICollection<Trade> Trade { get; set; } = new List<Trade>();
        public ICollection<PortfolioStock> PortfolioStock { get; set; } = new List<PortfolioStock>();
    }
}