using System;
namespace StockApi.Model
{
    public class PriceHistory
    {
        public int Id { get; set; }
        public float Price { get; set; }
        public DateTime Date { get; set; }
        public float Volume { get; set; }
        public int StockId { get; set; }
        public Stock? Stock { get; set; }
    }
}