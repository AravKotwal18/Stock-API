using Microsoft.EntityFrameworkCore;
using StockApi.Model;
using StockApi.Data;
using StockApi.Interface;
namespace StockApi.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly DataContext _context;
        public PortfolioRepository(DataContext context)
        {
            _context = context;
        }
        public bool PortfolioExists(int id)
        {
            return _context.Portfolios.Any(p => p.Id == id);
        }
        public ICollection<Portfolio> GetPortfolios()
        {
            return _context.Portfolios.ToList();
        }
        public Portfolio? GetPortfolio(int id)
        {
            return _context.Portfolios.Find(id);
        }
        public ICollection<PortfolioStock> GetPortfolioStocks(int portfolioId)
        {
            return _context.PortfolioStocks.Where(p => p.PortfolioId == portfolioId).ToList();
        }
        public bool CreatePortfolio(Portfolio portfolio)
        {
            _context.Portfolios.Add(portfolio);
            return Save();
        }
        public bool UpdatePortfolio(Portfolio portfolio)
        {
            _context.Portfolios.Update(portfolio);
            return Save();
        }
        public bool DeletePortfolio(Portfolio portfolio)
        {
            _context.Portfolios.Remove(portfolio);
            return Save();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}