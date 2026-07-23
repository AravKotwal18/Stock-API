using System;
namespace StockApi.Model
{
    public class Trade
    {
        public int Id { get; set; }
        public required string Type { get; set; }
        public float Price { get; set; }
        public int Quantity { get; set; }
        public DateTime TradeDate { get; set; }
        public int StockId { get; set; }
        public Stock? Stock { get; set; }
    }
}