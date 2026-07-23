namespace StockApi.Dto
{
    public class CreateStockDto
    {
        public required string Symbol { get; set; }
        public float CurrentPrice { get; set; }
        public float MarketCap { get; set; }
        public required string Exchange { get; set; }
        public int CompanyId { get; set; }
    }
}