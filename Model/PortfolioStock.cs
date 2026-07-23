using System;
namespace StockApi.Model
{
    public class PortfolioStock
    {
        public int PortfolioId { get; set; }
        public int StockId { get; set; }
        public Stock? Stock { get; set; }
        public Portfolio? Portfolio { get; set; }
    }
}