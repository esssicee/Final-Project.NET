using ETFInvestmentSimulator.Config;
using ETFInvestmentSimulator.Models;
using MySqlConnector;

namespace ETFInvestmentSimulator.Data;

public class PortfolioRepository
{
    public List<PortfolioItem> GetByUserId(int userId)
    {
        const string sql = @"
            SELECT p.portfolio_id, p.user_id, p.etf_id, p.portfolio_name,
                   e.ticker, e.etf_name, e.current_price,
                   p.investment_amount, p.monthly_contribution,
                   p.investment_years, p.expected_return,
                   p.investment_date, p.created_at
            FROM portfolios p
            INNER JOIN etfs e ON p.etf_id = e.etf_id
            WHERE p.user_id = @userId
            ORDER BY p.created_at DESC;";

        var list = new List<PortfolioItem>();
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@userId", userId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int dateOrd = reader.GetOrdinal("investment_date");
            var createdAt = reader.GetDateTime("created_at");
            list.Add(new PortfolioItem
            {
                Id = reader.GetInt32("portfolio_id"),
                UserId = reader.GetInt32("user_id"),
                EtfId = reader.GetInt32("etf_id"),
                PortfolioName = reader.GetString("portfolio_name"),
                EtfCode = reader.GetString("ticker"),
                EtfName = reader.GetString("etf_name"),
                EtfPrice = reader.GetDecimal("current_price"),
                InvestmentAmount = reader.GetDecimal("investment_amount"),
                MonthlyContribution = reader.GetDecimal("monthly_contribution"),
                InvestmentYears = reader.GetInt32("investment_years"),
                ExpectedReturn = reader.GetDecimal("expected_return"),
                InvestmentDate = reader.IsDBNull(dateOrd) ? createdAt.Date : reader.GetDateTime(dateOrd),
                CreatedAt = createdAt
            });
        }

        return list;
    }

    public int Add(PortfolioItem item)
    {
        const string sql = @"
            INSERT INTO portfolios
                (user_id, etf_id, portfolio_name, investment_amount, monthly_contribution, investment_years, expected_return, investment_date)
            VALUES
                (@userId, @etfId, @portfolioName, @investmentAmount, @monthlyContribution, @investmentYears, @expectedReturn, @investmentDate);
            SELECT LAST_INSERT_ID();";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@userId", item.UserId);
        BindCommon(cmd, item);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(PortfolioItem item)
    {
        const string sql = @"
            UPDATE portfolios
            SET etf_id = @etfId,
                portfolio_name = @portfolioName,
                investment_amount = @investmentAmount,
                monthly_contribution = @monthlyContribution,
                investment_years = @investmentYears,
                expected_return = @expectedReturn,
                investment_date = @investmentDate
            WHERE portfolio_id = @id AND user_id = @userId;";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.Parameters.AddWithValue("@userId", item.UserId);
        BindCommon(cmd, item);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id, int userId)
    {
        const string sql = "DELETE FROM portfolios WHERE portfolio_id = @id AND user_id = @userId;";
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.ExecuteNonQuery();
    }

    private static void BindCommon(MySqlCommand cmd, PortfolioItem item)
    {
        cmd.Parameters.AddWithValue("@etfId", item.EtfId);
        cmd.Parameters.AddWithValue("@portfolioName", item.PortfolioName);
        cmd.Parameters.AddWithValue("@investmentAmount", item.InvestmentAmount);
        cmd.Parameters.AddWithValue("@monthlyContribution", item.MonthlyContribution);
        cmd.Parameters.AddWithValue("@investmentYears", item.InvestmentYears);
        cmd.Parameters.AddWithValue("@expectedReturn", item.ExpectedReturn);
        cmd.Parameters.AddWithValue("@investmentDate", item.InvestmentDate.Date);
    }
}
