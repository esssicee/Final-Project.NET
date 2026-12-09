using ETFInvestmentSimulator.Models;
using ETFInvestmentSimulator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETFInvestmentSimulator.Controllers.Api;

[ApiController]
[Route("api/portfolio")]
public class PortfolioApiController : ControllerBase
{
    private readonly PortfolioService _portfolioService;

    public PortfolioApiController(PortfolioService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    [HttpGet]
    public ActionResult<List<PortfolioItem>> GetAll([FromQuery] int userId = 1)
    {
        var list = _portfolioService.GetUserPortfolio(userId, out string? err);
        if (!string.IsNullOrEmpty(err))
            return BadRequest(new { message = err });

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public ActionResult<PortfolioItem> GetById(int id, [FromQuery] int userId = 1)
    {
        var item = _portfolioService.GetUserPortfolio(userId, out _).FirstOrDefault(p => p.Id == id);
        if (item is null)
            return NotFound(new { message = $"Portfolio dengan ID {id} tidak ditemukan." });

        return Ok(item);
    }

    [HttpPost]
    public IActionResult Create([FromBody] PortfolioItem item)
    {
        if (item.UserId <= 0)
            item.UserId = 1;

        if (!_portfolioService.SavePortfolioEntry(item, isEdit: false, out string message))
            return BadRequest(new { message });

        var created = _portfolioService.GetUserPortfolio(item.UserId, out _).FirstOrDefault();
        return CreatedAtAction(nameof(GetById), new { id = created?.Id ?? 0, userId = item.UserId }, created ?? item);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] PortfolioItem item)
    {
        if (item.UserId <= 0)
            item.UserId = 1;

        var existing = _portfolioService.GetUserPortfolio(item.UserId, out _).FirstOrDefault(p => p.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Portfolio dengan ID {id} tidak ditemukan." });

        item.Id = id;
        if (!_portfolioService.SavePortfolioEntry(item, isEdit: true, out string message))
            return BadRequest(new { message });

        return Ok(new { message, data = _portfolioService.GetUserPortfolio(item.UserId, out _).FirstOrDefault(p => p.Id == id) });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id, [FromQuery] int userId = 1)
    {
        var existing = _portfolioService.GetUserPortfolio(userId, out _).FirstOrDefault(p => p.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Portfolio dengan ID {id} tidak ditemukan." });

        if (!_portfolioService.DeletePortfolioEntry(id, userId, out string message))
            return BadRequest(new { message });

        return Ok(new { message });
    }
}
