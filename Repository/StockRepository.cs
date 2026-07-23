using Microsoft.EntityFrameworkCore;
using StockApi.Model;
using StockApi.Data;
using StockApi.Interface;
namespace StockApi.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly DataContext _context;
        public StockRepository(DataContext context)
        {
            _context = context;
        }
        public bool StockExists(int id)
        {
            return _context.Stocks.Any(s => s.Id == id);
        }
        public ICollection<Stock> GetStocks()
        {
            return _context.Stocks.ToList();
        }
        public Stock? GetStock(int id)
        {
            return _context.Stocks.Find(id);
        }
        public Stock? GetStock(string symbol)
        {
            return _context.Stocks.FirstOrDefault(s => s.Symbol == symbol);
        }
        public bool CreateStock(Stock stock)
        {
            _context.Stocks.Add(stock);
            return Save();
        }
        public bool UpdateStock(Stock stock)
        {
            _context.Stocks.Update(stock);
            return Save();
        }
        public bool DeleteStock(Stock stock)
        {
            _context.Stocks.Remove(stock);
            return Save();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}