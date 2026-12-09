using ETFInvestmentSimulator.Models;
using ETFInvestmentSimulator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETFInvestmentSimulator.Controllers;

public class PortfolioController : Controller
{
    private readonly PortfolioService _portfolioService;
    private readonly EtfService _etfService;

    public PortfolioController(PortfolioService portfolioService, EtfService etfService)
    {
        _portfolioService = portfolioService;
        _etfService = etfService;
    }

    public IActionResult Index()
    {
        int userId = 1;
        var items = _portfolioService.GetUserPortfolio(userId, out string? err);
        if (!string.IsNullOrEmpty(err))
            ViewBag.ErrorMessage = err;

        return View(items);
    }

    public IActionResult Create()
    {
        ViewBag.Etfs = _etfService.GetAll(out _);
        return View(new PortfolioItem
        {
            InvestmentYears = 10,
            MonthlyContribution = 500m,
            InvestmentDate = DateTime.Today
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PortfolioItem item)
    {
        item.UserId = 1;
        if (_portfolioService.SavePortfolioEntry(item, isEdit: false, out string message))
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Etfs = _etfService.GetAll(out _);
        ViewBag.ErrorMessage = message;
        return View(item);
    }

    public IActionResult Edit(int id)
    {
        int userId = 1;
        var item = _portfolioService.GetUserPortfolio(userId, out _).FirstOrDefault(p => p.Id == id);
        if (item is null)
            return NotFound();

        ViewBag.Etfs = _etfService.GetAll(out _);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, PortfolioItem item)
    {
        item.Id = id;
        item.UserId = 1;
        if (_portfolioService.SavePortfolioEntry(item, isEdit: true, out string message))
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Etfs = _etfService.GetAll(out _);
        ViewBag.ErrorMessage = message;
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        int userId = 1;
        if (_portfolioService.DeletePortfolioEntry(id, userId, out string message))
            TempData["SuccessMessage"] = message;
        else
            TempData["ErrorMessage"] = message;

        return RedirectToAction(nameof(Index));
    }
}
