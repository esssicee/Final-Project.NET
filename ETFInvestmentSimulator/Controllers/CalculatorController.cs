using ETFInvestmentSimulator.Models;
using ETFInvestmentSimulator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETFInvestmentSimulator.Controllers;

public class CalculatorController : Controller
{
    private readonly EtfService _etfService;
    private readonly CalculatorService _calculatorService;

    public CalculatorController(EtfService etfService, CalculatorService calculatorService)
    {
        _etfService = etfService;
        _calculatorService = calculatorService;
    }

    public IActionResult Index(
        int? etfId,
        decimal initialInvestment = 10000m,
        decimal monthlyContribution = 500m,
        decimal? annualReturn = null,
        int years = 10)
    {
        var etfs = _etfService.GetAll(out _);
        ViewBag.Etfs = etfs;

        var selectedEtf = etfId.HasValue
            ? etfs.FirstOrDefault(e => e.Id == etfId.Value)
            : etfs.FirstOrDefault();

        decimal effectiveReturn = annualReturn ?? selectedEtf?.AnnualReturn ?? 8.0m;

        ViewBag.SelectedEtfId = selectedEtf?.Id ?? 0;
        ViewBag.InitialInvestment = initialInvestment;
        ViewBag.MonthlyContribution = monthlyContribution;
        ViewBag.AnnualReturn = effectiveReturn;
        ViewBag.Years = years;

        try
        {
            var result = CalculatorService.CalculateCompoundGrowth(
                initialInvestment,
                monthlyContribution,
                effectiveReturn,
                years);
            return View(result);
        }
        catch (Exception ex)
        {
            ViewBag.ErrorMessage = ex.Message;
            return View(null);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save(int etfId, decimal initialInvestment, decimal monthlyContribution, decimal annualReturn, int years)
    {
        int userId = 1;
        var etf = _etfService.GetAll(out _).FirstOrDefault(e => e.Id == etfId);
        if (etf is null)
        {
            TempData["ErrorMessage"] = "ETF tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        var result = CalculatorService.CalculateCompoundGrowth(initialInvestment, monthlyContribution, annualReturn, years);
        if (_calculatorService.SaveSimulation(userId, etf.Id, etf.EtfCode, result, out string msg))
            TempData["SuccessMessage"] = msg;
        else
            TempData["ErrorMessage"] = msg;

        return RedirectToAction(nameof(Index), new { etfId, initialInvestment, monthlyContribution, annualReturn, years });
    }

    public IActionResult ExportCsv(int etfId, decimal initialInvestment, decimal monthlyContribution, decimal annualReturn, int years)
    {
        var etf = _etfService.GetAll(out _).FirstOrDefault(e => e.Id == etfId);
        string label = etf?.DisplayLabel ?? "Custom Simulation";
        var result = CalculatorService.CalculateCompoundGrowth(initialInvestment, monthlyContribution, annualReturn, years);

        string tempPath = Path.Combine(Path.GetTempPath(), $"etf_sim_{Guid.NewGuid():N}.csv");
        ExportService.ExportProjectionToCsv(tempPath, label, result, out _);
        byte[] bytes = System.IO.File.ReadAllBytes(tempPath);
        System.IO.File.Delete(tempPath);

        return File(bytes, "text/csv", $"Proyeksi_ETF_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    public IActionResult ExportPdf(int etfId, decimal initialInvestment, decimal monthlyContribution, decimal annualReturn, int years)
    {
        var etf = _etfService.GetAll(out _).FirstOrDefault(e => e.Id == etfId);
        string label = etf?.DisplayLabel ?? "Custom Simulation";
        var result = CalculatorService.CalculateCompoundGrowth(initialInvestment, monthlyContribution, annualReturn, years);

        string tempPath = Path.Combine(Path.GetTempPath(), $"etf_sim_{Guid.NewGuid():N}.pdf");
        ExportService.ExportProjectionToPdf(tempPath, label, result, out _);
        byte[] bytes = System.IO.File.ReadAllBytes(tempPath);
        System.IO.File.Delete(tempPath);

        return File(bytes, "application/pdf", $"Proyeksi_ETF_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }
}
