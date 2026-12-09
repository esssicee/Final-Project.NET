using ETFInvestmentSimulator.Data;
using ETFInvestmentSimulator.Models;

namespace ETFInvestmentSimulator.Services;

public sealed record CalculationResult(
    decimal InitialInvestment,
    decimal MonthlyContribution,
    decimal AnnualReturnPercent,
    int Years,
    decimal TotalContributedCapital,
    decimal FutureValue,
    decimal EstimatedProfit,
    decimal GrowthPercentage,
    List<ProjectionRow> YearlyProjections);

public class CalculatorService
{
    private readonly PortfolioRepository _portfolioRepo = new();
    private readonly SimulationRepository _simulationRepo = new();

    /// <summary>
    /// Menghitung compound growth bulanan (setoran di awal bulan):
    /// FV = P(1+r)^n + PMT * [((1+r)^n - 1) / r] * (1+r)
    /// dengan r = R / 12, n = years * 12.
    /// </summary>
    public static CalculationResult CalculateCompoundGrowth(
        decimal initialInvestment,
        decimal monthlyContribution,
        decimal annualReturnPercent,
        int years)
    {
        if (initialInvestment <= 0)
            throw new ArgumentOutOfRangeException(nameof(initialInvestment), "Modal awal harus lebih dari 0.");
        if (monthlyContribution < 0)
            throw new ArgumentOutOfRangeException(nameof(monthlyContribution), "Investasi bulanan tidak boleh negatif.");
        if (years < 1 || years > 100)
            throw new ArgumentOutOfRangeException(nameof(years), "Periode harus 1 hingga 100 tahun.");
        if (annualReturnPercent <= -100 || annualReturnPercent > 1000)
            throw new ArgumentOutOfRangeException(nameof(annualReturnPercent), "Return tahunan tidak valid.");

        int totalMonths = years * 12;
        double annualRate = (double)(annualReturnPercent / 100m);
        double monthlyRate = annualRate / 12.0;

        decimal totalContributed = Math.Round(initialInvestment + (monthlyContribution * totalMonths), 2);

        double p = (double)initialInvestment;
        double pmt = (double)monthlyContribution;
        double futureValueDouble;

        if (Math.Abs(monthlyRate) < 1e-12)
        {
            futureValueDouble = p + (pmt * totalMonths);
        }
        else
        {
            double growthFactor = Math.Pow(1.0 + monthlyRate, totalMonths);
            futureValueDouble = (p * growthFactor) + (pmt * ((growthFactor - 1.0) / monthlyRate) * (1.0 + monthlyRate));
        }

        decimal futureValue = Math.Round((decimal)futureValueDouble, 2);
        decimal estimatedProfit = Math.Round(futureValue - totalContributed, 2);
        decimal growthPct = totalContributed > 0
            ? Math.Round((estimatedProfit / totalContributed) * 100m, 2)
            : 0m;

        // Proyeksi per tahun yang konsisten dengan compounding bulanan
        var rows = new List<ProjectionRow>(years);
        double runningBalance = p;

        for (int year = 1; year <= years; year++)
        {
            decimal startingBalance = Math.Round((decimal)runningBalance, 2);

            for (int month = 1; month <= 12; month++)
            {
                runningBalance = (runningBalance + pmt) * (1.0 + monthlyRate);
            }

            decimal annualContribution = Math.Round(monthlyContribution * 12m, 2);
            decimal cumulativeCapital = Math.Round(initialInvestment + (monthlyContribution * year * 12m), 2);
            decimal endingBalance = Math.Round((decimal)runningBalance, 2);
            decimal annualProfit = Math.Round(endingBalance - startingBalance - annualContribution, 2);
            decimal cumulativeProfit = Math.Round(endingBalance - cumulativeCapital, 2);

            rows.Add(new ProjectionRow
            {
                Year = year,
                StartingBalance = startingBalance,
                AnnualContribution = annualContribution,
                CumulativeCapital = cumulativeCapital,
                AnnualProfit = annualProfit,
                CumulativeProfit = cumulativeProfit,
                EndingBalance = endingBalance
            });
        }

        return new CalculationResult(
            initialInvestment,
            monthlyContribution,
            annualReturnPercent,
            years,
            totalContributed,
            futureValue,
            estimatedProfit,
            growthPct,
            rows);
    }

    public bool SaveSimulation(int userId, int etfId, string etfCode, CalculationResult result, out string message)
    {
        try
        {
            int portfolioId = _portfolioRepo.Add(new PortfolioItem
            {
                UserId = userId,
                EtfId = etfId,
                PortfolioName = $"Simulasi {etfCode} ({result.Years} Thn)",
                InvestmentAmount = result.InitialInvestment,
                MonthlyContribution = result.MonthlyContribution,
                InvestmentYears = result.Years,
                ExpectedReturn = result.AnnualReturnPercent,
                InvestmentDate = DateTime.Today
            });

            _simulationRepo.AddWithDetails(new InvestmentSimulation
            {
                PortfolioId = portfolioId,
                InitialAmount = result.InitialInvestment,
                MonthlyContribution = result.MonthlyContribution,
                AnnualReturn = result.AnnualReturnPercent,
                TotalYears = result.Years,
                FinalValue = result.FutureValue,
                TotalContributed = result.TotalContributedCapital,
                EstimatedProfit = result.EstimatedProfit
            }, result.YearlyProjections);

            message = "Simulasi dan detail tahunan berhasil disimpan ke database.";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal menyimpan simulasi: {ex.Message}";
            return false;
        }
    }

    public List<RecentActivityItem> GetRecentActivities(int userId, out string? errorMessage)
    {
        try
        {
            errorMessage = null;
            return _simulationRepo.GetRecentActivities(userId);
        }
        catch (Exception ex)
        {
            errorMessage = $"Gagal memuat aktivitas terbaru: {ex.Message}";
            return new List<RecentActivityItem>();
        }
    }
}
