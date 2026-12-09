using ETFInvestmentSimulator.Config;
using ETFInvestmentSimulator.Models;
using MySqlConnector;

namespace ETFInvestmentSimulator.Data;

public class EtfRepository
{
    public List<Etf> GetAll()
    {
        const string sql = @"
            SELECT etf_id, ticker, etf_name, description, provider, current_price, annual_return, expense_ratio, created_at
            FROM etfs
            ORDER BY ticker ASC;";

        var list = new List<Etf>();
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapReader(reader));
        }

        return list;
    }

    public Etf? GetById(int id)
    {
        const string sql = @"
            SELECT etf_id, ticker, etf_name, description, provider, current_price, annual_return, expense_ratio, created_at
            FROM etfs
            WHERE etf_id = @id
            LIMIT 1;";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public bool ExistsByCode(string ticker, int? excludeId = null)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM etfs
            WHERE UPPER(ticker) = UPPER(@ticker)
              AND (@excludeId IS NULL OR etf_id <> @excludeId);";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ticker", ticker);
        cmd.Parameters.AddWithValue("@excludeId", excludeId.HasValue ? excludeId.Value : DBNull.Value);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public void Add(Etf etf)
    {
        const string sql = @"
            INSERT INTO etfs (ticker, etf_name, description, provider, current_price, annual_return, expense_ratio)
            VALUES (@ticker, @etfName, @description, @provider, @currentPrice, @annualReturn, @expenseRatio);";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        BindParameters(cmd, etf);
        cmd.ExecuteNonQuery();
    }

    public void Update(Etf etf)
    {
        const string sql = @"
            UPDATE etfs
            SET ticker = @ticker,
                etf_name = @etfName,
                description = @description,
                provider = @provider,
                current_price = @currentPrice,
                annual_return = @annualReturn,
                expense_ratio = @expenseRatio
            WHERE etf_id = @id;";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", etf.Id);
        BindParameters(cmd, etf);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM etfs WHERE etf_id = @id;";
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public int CountAll()
    {
        const string sql = "SELECT COUNT(*) FROM etfs;";
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static void BindParameters(MySqlCommand cmd, Etf etf)
    {
        cmd.Parameters.AddWithValue("@ticker", etf.EtfCode);
        cmd.Parameters.AddWithValue("@etfName", etf.EtfName);
        cmd.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(etf.Description) ? DBNull.Value : etf.Description);
        cmd.Parameters.AddWithValue("@provider", string.IsNullOrWhiteSpace(etf.Provider) ? DBNull.Value : etf.Provider);
        cmd.Parameters.AddWithValue("@currentPrice", etf.Price);
        cmd.Parameters.AddWithValue("@annualReturn", etf.AnnualReturn);
        cmd.Parameters.AddWithValue("@expenseRatio", etf.ExpenseRatio);
    }

    private static Etf MapReader(MySqlDataReader reader)
    {
        int descOrd = reader.GetOrdinal("description");
        int providerOrd = reader.GetOrdinal("provider");
        int expenseOrd = reader.GetOrdinal("expense_ratio");

        return new Etf
        {
            Id = reader.GetInt32("etf_id"),
            EtfCode = reader.GetString("ticker"),
            EtfName = reader.GetString("etf_name"),
            Description = reader.IsDBNull(descOrd) ? null : reader.GetString(descOrd),
            Provider = reader.IsDBNull(providerOrd) ? null : reader.GetString(providerOrd),
            Price = reader.GetDecimal("current_price"),
            AnnualReturn = reader.GetDecimal("annual_return"),
            ExpenseRatio = reader.IsDBNull(expenseOrd) ? 0m : reader.GetDecimal(expenseOrd),
            CreatedAt = reader.GetDateTime("created_at")
        };
    }
}
