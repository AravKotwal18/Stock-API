namespace StockApi.Dto
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Sector { get; set; }
        public required string Country { get; set; }
    }
}
