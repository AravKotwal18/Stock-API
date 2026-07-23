namespace StockApi.Dto
{
    public class PriceHistoryDto
    {
        public int Id { get; set; }
        public float Price { get; set; }
        public DateTime Date { get; set; }
        public float Volume { get; set; }
    }
}