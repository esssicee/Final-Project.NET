using ETFInvestmentSimulator.Data;
using ETFInvestmentSimulator.Models;
using ETFInvestmentSimulator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETFInvestmentSimulator.Controllers.Api;

[ApiController]
[Route("api/etfs")]
public class EtfsApiController : ControllerBase
{
    private readonly EtfService _etfService;
    private readonly EtfRepository _etfRepo;

    public EtfsApiController(EtfService etfService, EtfRepository etfRepo)
    {
        _etfService = etfService;
        _etfRepo = etfRepo;
    }

    [HttpGet]
    public ActionResult<List<Etf>> GetAll()
    {
        var list = _etfService.GetAll(out string? err);
        if (!string.IsNullOrEmpty(err))
            return BadRequest(new { message = err });

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Etf> GetById(int id)
    {
        var etf = _etfRepo.GetById(id);
        if (etf is null)
            return NotFound(new { message = $"ETF dengan ID {id} tidak ditemukan." });

        return Ok(etf);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Etf etf)
    {
        if (!_etfService.Save(etf, isEdit: false, out string message))
            return BadRequest(new { message });

        var created = _etfService.GetAll(out _)
            .FirstOrDefault(e => e.EtfCode.Equals(etf.EtfCode, StringComparison.OrdinalIgnoreCase));

        return CreatedAtAction(nameof(GetById), new { id = created?.Id ?? 0 }, created ?? etf);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Etf etf)
    {
        var existing = _etfRepo.GetById(id);
        if (existing is null)
            return NotFound(new { message = $"ETF dengan ID {id} tidak ditemukan." });

        etf.Id = id;
        if (!_etfService.Save(etf, isEdit: true, out string message))
            return BadRequest(new { message });

        return Ok(new { message, data = _etfRepo.GetById(id) });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var existing = _etfRepo.GetById(id);
        if (existing is null)
            return NotFound(new { message = $"ETF dengan ID {id} tidak ditemukan." });

        if (!_etfService.Delete(id, out string message))
            return BadRequest(new { message });

        return Ok(new { message });
    }
}
