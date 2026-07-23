using Microsoft.AspNetCore.Mvc;
using StockApi.Model;
using StockApi.Dto;
using StockApi.Interface;
namespace StockApi.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioRepository _portfolioRepository;
        public PortfolioController(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }

        [HttpGet]
        public IActionResult GetPortfolios()
        {
            var portfolios = _portfolioRepository.GetPortfolios();
            return Ok(portfolios);
        }

        [HttpGet("{id}")]
        public IActionResult GetPortfolio(int id)
        {
            var portfolio = _portfolioRepository.GetPortfolio(id);
            if (portfolio == null)
                return NotFound();
            return Ok(portfolio);
        }

        [HttpPost]
        public IActionResult CreatePortfolio([FromBody] CreatePortfolioDto portfolioDto)
        {
            if (portfolioDto == null)
                return BadRequest();
            var portfolio = new Portfolio
            {
                OwnerName = portfolioDto.OwnerName,
                TotalValue = 0,
                CreatedAt = DateTime.Now
            };
            if (!_portfolioRepository.CreatePortfolio(portfolio))
                return BadRequest("Failed to create portfolio");
            return CreatedAtAction(nameof(GetPortfolio), new { id = portfolio.Id }, portfolio);
        }

        [HttpPut("{id}")]
        public IActionResult UpdatePortfolio(int id, [FromBody] UpdatePortfolioDto portfolioDto)
        {
            if (portfolioDto == null)
                return BadRequest();
            if (!_portfolioRepository.PortfolioExists(id))
                return NotFound();
            var portfolio = _portfolioRepository.GetPortfolio(id);
            if (portfolio == null)
                return NotFound();
            portfolio.OwnerName = portfolioDto.OwnerName;
            if (!_portfolioRepository.UpdatePortfolio(portfolio))
                return BadRequest("Failed to update portfolio");
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePortfolio(int id)
        {
            var portfolio = _portfolioRepository.GetPortfolio(id);
            if (portfolio == null)
                return NotFound();
            if (!_portfolioRepository.DeletePortfolio(portfolio))
                return BadRequest("Failed to delete portfolio");
            return NoContent();
        }
    }
}