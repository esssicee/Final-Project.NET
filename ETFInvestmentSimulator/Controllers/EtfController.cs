using ETFInvestmentSimulator.Data;
using ETFInvestmentSimulator.Models;
using ETFInvestmentSimulator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETFInvestmentSimulator.Controllers;

public class EtfController : Controller
{
    private readonly EtfService _etfService;
    private readonly EtfRepository _etfRepo;

    public EtfController(EtfService etfService, EtfRepository etfRepo)
    {
        _etfService = etfService;
        _etfRepo = etfRepo;
    }

    public IActionResult Index(string? search)
    {
        var etfs = _etfService.GetAll(out string? err);
        if (!string.IsNullOrEmpty(err))
            ViewBag.ErrorMessage = err;

        if (!string.IsNullOrWhiteSpace(search))
        {
            etfs = etfs.Where(e =>
                e.EtfCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                e.EtfName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (e.Provider?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        }

        ViewBag.Search = search;
        return View(etfs);
    }

    public IActionResult Create()
    {
        return View(new Etf { ExpenseRatio = 0.03m });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Etf etf)
    {
        if (_etfService.Save(etf, isEdit: false, out string message))
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        ViewBag.ErrorMessage = message;
        return View(etf);
    }

    public IActionResult Edit(int id)
    {
        var etf = _etfRepo.GetById(id);
        if (etf is null)
            return NotFound();

        return View(etf);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Etf etf)
    {
        etf.Id = id;
        if (_etfService.Save(etf, isEdit: true, out string message))
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        ViewBag.ErrorMessage = message;
        return View(etf);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (_etfService.Delete(id, out string message))
            TempData["SuccessMessage"] = message;
        else
            TempData["ErrorMessage"] = message;

        return RedirectToAction(nameof(Index));
    }
}
