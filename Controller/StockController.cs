using Microsoft.AspNetCore.Mvc;
using StockApi.Model;
using StockApi.Dto;
using StockApi.Interface;
namespace StockApi.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly IStockRepository _stockRepository;
        public StockController(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }

        [HttpGet]
        public IActionResult GetStocks()
        {
            var stocks = _stockRepository.GetStocks();
            return Ok(stocks);
        }

        [HttpGet("{id}")]
        public IActionResult GetStock(int id)
        {
            var stock = _stockRepository.GetStock(id);
            if (stock == null)
                return NotFound();
            return Ok(stock);
        }

        [HttpPost]
        public IActionResult CreateStock([FromBody] CreateStockDto stockDto)
        {
            if (stockDto == null)
                return BadRequest();
            var stock = new Stock
            {
                Symbol = stockDto.Symbol,
                CurrentPrice = stockDto.CurrentPrice,
                MarketCap = stockDto.MarketCap,
                Exchange = stockDto.Exchange,
                CompanyId = stockDto.CompanyId
            };
            if (!_stockRepository.CreateStock(stock))
                return BadRequest("Failed to create stock");

            return CreatedAtAction(nameof(GetStock), new { id = stock.Id }, stock);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStock(int id, [FromBody] UpdateStockDto stockDto)
        {
            if (stockDto == null)
                return BadRequest();
            if (!_stockRepository.StockExists(id))
                return NotFound();
            var stock = _stockRepository.GetStock(id);
            if (stock == null)
                return NotFound();
            stock.Symbol = stockDto.Symbol;
            stock.CurrentPrice = stockDto.CurrentPrice;
            stock.MarketCap = stockDto.MarketCap;
            stock.Exchange = stockDto.Exchange;
            if (!_stockRepository.UpdateStock(stock))
                return BadRequest("Failed to update stock");
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStock(int id)
        {
            var stock = _stockRepository.GetStock(id);
            if (stock == null)
                return NotFound();
            if (!_stockRepository.DeleteStock(stock))
                return BadRequest("Failed to delete stock");
            return NoContent();
        }
    }
}