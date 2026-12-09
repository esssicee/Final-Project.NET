using ETFInvestmentSimulator.Data;
using ETFInvestmentSimulator.Models;
using MySqlConnector;

namespace ETFInvestmentSimulator.Services;

public class EtfService
{
    private readonly EtfRepository _repo = new();

    public List<Etf> GetAll(out string? errorMessage)
    {
        try
        {
            errorMessage = null;
            return _repo.GetAll();
        }
        catch (Exception ex)
        {
            errorMessage = $"Gagal memuat data ETF: {ex.Message}";
            return new List<Etf>();
        }
    }

    public int CountAll(out string? errorMessage)
    {
        try
        {
            errorMessage = null;
            return _repo.CountAll();
        }
        catch (Exception ex)
        {
            errorMessage = $"Gagal menghitung jumlah ETF: {ex.Message}";
            return 0;
        }
    }

    public bool Save(Etf etf, bool isEdit, out string message)
    {
        if (string.IsNullOrWhiteSpace(etf.EtfCode))
        {
            message = "Kode / Ticker ETF wajib diisi.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(etf.EtfName))
        {
            message = "Nama ETF wajib diisi.";
            return false;
        }

        if (etf.Price <= 0)
        {
            message = "Harga ETF harus lebih besar dari 0.";
            return false;
        }

        if (etf.AnnualReturn <= -100 || etf.AnnualReturn > 1000)
        {
            message = "Estimasi return tahunan harus antara -99.99% hingga 1000%.";
            return false;
        }

        if (etf.ExpenseRatio < 0)
        {
            message = "Expense ratio tidak boleh bernilai negatif.";
            return false;
        }

        etf.EtfCode = etf.EtfCode.Trim().ToUpperInvariant();
        etf.EtfName = etf.EtfName.Trim();
        etf.Provider = string.IsNullOrWhiteSpace(etf.Provider) ? null : etf.Provider.Trim();
        etf.Description = string.IsNullOrWhiteSpace(etf.Description) ? null : etf.Description.Trim();

        try
        {
            int? excludeId = isEdit ? etf.Id : null;
            if (_repo.ExistsByCode(etf.EtfCode, excludeId))
            {
                message = $"Kode ETF '{etf.EtfCode}' sudah digunakan.";
                return false;
            }

            if (isEdit)
            {
                _repo.Update(etf);
                message = "Data ETF berhasil diperbarui.";
            }
            else
            {
                _repo.Add(etf);
                message = "Data ETF berhasil ditambahkan.";
            }

            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal menyimpan data ETF: {ex.Message}";
            return false;
        }
    }

    public bool Delete(int id, out string message)
    {
        try
        {
            _repo.Delete(id);
            message = "Data ETF berhasil dihapus.";
            return true;
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            message = "ETF ini tidak dapat dihapus karena masih digunakan di data Portfolio.";
            return false;
        }
        catch (Exception ex)
        {
            message = $"Gagal menghapus data ETF: {ex.Message}";
            return false;
        }
    }
}
