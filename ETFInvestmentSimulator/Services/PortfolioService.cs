using ETFInvestmentSimulator.Data;
using ETFInvestmentSimulator.Models;

namespace ETFInvestmentSimulator.Services;

public class PortfolioService
{
    private readonly PortfolioRepository _portfolioRepo = new();
    private readonly EtfRepository _etfRepo = new();
    private readonly SimulationRepository _simulationRepo = new();

    public List<PortfolioItem> GetUserPortfolio(int userId, out string? errorMessage)
    {
        try
        {
            errorMessage = null;
            return _portfolioRepo.GetByUserId(userId);
        }
        catch (Exception ex)
        {
            errorMessage = $"Gagal memuat portofolio: {ex.Message}";
            return new List<PortfolioItem>();
        }
    }

    public bool SavePortfolioEntry(PortfolioItem item, bool isEdit, out string message)
    {
        if (string.IsNullOrWhiteSpace(item.PortfolioName))
        {
            message = "Nama portofolio wajib diisi.";
            return false;
        }

        if (item.EtfId <= 0)
        {
            message = "Pilih ETF terlebih dahulu.";
            return false;
        }

        if (item.InvestmentAmount <= 0)
        {
            message = "Modal investasi awal harus lebih besar dari 0.";
            return false;
        }

        if (item.MonthlyContribution < 0)
        {
            message = "Investasi bulanan tidak boleh bernilai negatif.";
            return false;
        }

        if (item.InvestmentYears < 1 || item.InvestmentYears > 100)
        {
            message = "Periode investasi harus antara 1 sampai 100 tahun.";
            return false;
        }

        if (item.ExpectedReturn <= -100 || item.ExpectedReturn > 1000)
        {
            message = "Estimasi return tahunan harus antara -99.99% hingga 1000%.";
            return false;
        }

        item.PortfolioName = item.PortfolioName.Trim();

        try
        {
            var etf = _etfRepo.GetById(item.EtfId);
            if (etf is null)
            {
                message = "Data ETF yang dipilih tidak ditemukan.";
                return false;
            }

            var calc = CalculatorService.CalculateCompoundGrowth(
                item.InvestmentAmount,
                item.MonthlyContribution,
                item.ExpectedReturn,
                item.InvestmentYears);

            var sim = new InvestmentSimulation
            {
                InitialAmount = item.InvestmentAmount,
                MonthlyContribution = item.MonthlyContribution,
                AnnualReturn = item.ExpectedReturn,
                TotalYears = item.InvestmentYears,
                FinalValue = calc.FutureValue,
                TotalContributed = calc.TotalContributedCapital,
                EstimatedProfit = calc.EstimatedProfit
            };

            if (isEdit)
            {
                _portfolioRepo.Update(item);
                _simulationRepo.ReplaceForPortfolio(item.Id, sim, calc.YearlyProjections);
                message = "Portofolio dan proyeksi simulasi berhasil diperbarui.";
            }
            else
            {
                int portfolioId = _portfolioRepo.Add(item);
                sim.PortfolioId = portfolioId;
                _simulationRepo.AddWithDetails(sim, calc.YearlyProjections);
                message = "Portofolio dan proyeksi simulasi berhasil disimpan ke database.";
            }

            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal menyimpan portofolio: {ex.Message}";
            return false;
        }
    }

    public bool DeletePortfolioEntry(int portfolioId, int userId, out string message)
    {
        try
        {
            _portfolioRepo.Delete(portfolioId, userId);
            message = "Entri portofolio berhasil dihapus.";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal menghapus portofolio: {ex.Message}";
            return false;
        }
    }
}
