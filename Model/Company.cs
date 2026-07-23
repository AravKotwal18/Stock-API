using System;
namespace StockApi.Model
{
    public class Company
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Sector { get; set; }
        public required string Country { get; set; }
        public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    }
}