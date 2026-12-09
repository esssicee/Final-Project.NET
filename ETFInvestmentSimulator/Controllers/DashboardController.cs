using ETFInvestmentSimulator.Models;
using ETFInvestmentSimulator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETFInvestmentSimulator.Controllers;

public class DashboardController : Controller
{
    private readonly EtfService _etfService;
    private readonly PortfolioService _portfolioService;
    private readonly CalculatorService _calculatorService;

    public DashboardController(
        EtfService etfService,
        PortfolioService portfolioService,
        CalculatorService calculatorService)
    {
        _etfService = etfService;
        _portfolioService = portfolioService;
        _calculatorService = calculatorService;
    }

    public IActionResult Index()
    {
        int userId = 1;
        int etfCount = _etfService.CountAll(out string? etfError);
        var portfolios = _portfolioService.GetUserPortfolio(userId, out string? portError);
        var activities = _calculatorService.GetRecentActivities(userId, out string? actError);

        decimal totalContributed = 0m;
        decimal totalProjected = 0m;
        var summaryRows = new List<DashboardPortfolioRow>();

        foreach (var p in portfolios)
        {
            var calc = CalculatorService.CalculateCompoundGrowth(
                p.InvestmentAmount,
                p.MonthlyContribution,
                p.ExpectedReturn,
                p.InvestmentYears);

            totalContributed += calc.TotalContributedCapital;
            totalProjected += calc.FutureValue;

            summaryRows.Add(new DashboardPortfolioRow
            {
                PortfolioName = p.PortfolioName,
                EtfCode = p.EtfCode,
                EtfName = p.EtfName,
                InitialCapital = p.InvestmentAmount,
                MonthlyContribution = p.MonthlyContribution,
                ExpectedReturn = p.ExpectedReturn,
                Years = p.InvestmentYears,
                FutureValue = calc.FutureValue,
                EstimatedProfit = calc.EstimatedProfit
            });
        }

        ViewBag.TotalContributed = totalContributed;
        ViewBag.EtfCount = etfCount;
        ViewBag.PortfolioCount = portfolios.Count;
        ViewBag.TotalProjected = totalProjected;
        ViewBag.Activities = activities;
        ViewBag.ErrorMessage = etfError ?? portError ?? actError;

        return View(summaryRows);
    }

    public IActionResult Error()
    {
        return Content("Terjadi kesalahan pada aplikasi. Silakan periksa koneksi database MySQL Anda.");
    }
}

public class DashboardPortfolioRow
{
    public string PortfolioName { get; set; } = string.Empty;
    public string EtfCode { get; set; } = string.Empty;
    public string EtfName { get; set; } = string.Empty;
    public decimal InitialCapital { get; set; }
    public decimal MonthlyContribution { get; set; }
    public decimal ExpectedReturn { get; set; }
    public int Years { get; set; }
    public decimal FutureValue { get; set; }
    public decimal EstimatedProfit { get; set; }
}
