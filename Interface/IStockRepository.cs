using StockApi.Model;
namespace StockApi.Interface
{
    public interface IStockRepository
    {
        ICollection<Stock> GetStocks();
        Stock? GetStock(int id);
        Stock? GetStock(string title);
        bool StockExists(int id);
        bool CreateStock(Stock stock);
        bool UpdateStock(Stock stock);
        bool DeleteStock(Stock stock);
    }
}