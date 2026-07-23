namespace StockApi.Dto
{
    public class TradeDto
    {
        public int Id { get; set; }
        public required string Type { get; set; }
        public float Price { get; set; }
        public int Quantity { get; set; }
        public DateTime TradeDate { get; set; }
    }
}