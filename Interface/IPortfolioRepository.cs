using StockApi.Model;
namespace StockApi.Interface
{
    public interface IPortfolioRepository
    {
        ICollection<Portfolio> GetPortfolios();
        Portfolio? GetPortfolio(int id);
        ICollection<PortfolioStock> GetPortfolioStocks(int portfolioId);
        bool PortfolioExists(int id);
        bool CreatePortfolio(Portfolio portfolio);
        bool UpdatePortfolio(Portfolio portfolio);
        bool DeletePortfolio(Portfolio portfolio);
    }
}