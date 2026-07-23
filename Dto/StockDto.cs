namespace StockApi.Dto
{
    public class StockDto
    {
        public int Id { get; set; }
        public required string Symbol { get; set; }
        public float CurrentPrice { get; set; }
        public float MarketCap { get; set; }
        public required string Exchange { get; set; }
    }
}