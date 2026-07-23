namespace StockApi.Dto
{
    public class PortfolioDto
    {
        public int Id { get; set; }
        public required string OwnerName { get; set; }
        public float TotalValue { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}