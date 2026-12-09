using ETFInvestmentSimulator.Config;
using ETFInvestmentSimulator.Models;
using MySqlConnector;

namespace ETFInvestmentSimulator.Data;

public class SimulationRepository
{
    public List<InvestmentSimulation> GetByUserId(int userId)
    {
        const string sql = @"
            SELECT s.simulation_id, s.portfolio_id, e.ticker, e.etf_name,
                   s.initial_amount, s.monthly_contribution, s.annual_return, s.total_years,
                   s.final_value, s.total_contributed, s.estimated_profit, s.simulation_date
            FROM simulations s
            INNER JOIN portfolios p ON s.portfolio_id = p.portfolio_id
            INNER JOIN etfs e ON p.etf_id = e.etf_id
            WHERE p.user_id = @userId
            ORDER BY s.simulation_date DESC;";

        var list = new List<InvestmentSimulation>();
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@userId", userId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new InvestmentSimulation
            {
                Id = reader.GetInt32("simulation_id"),
                PortfolioId = reader.GetInt32("portfolio_id"),
                EtfCode = reader.GetString("ticker"),
                EtfName = reader.GetString("etf_name"),
                InitialAmount = reader.GetDecimal("initial_amount"),
                MonthlyContribution = reader.GetDecimal("monthly_contribution"),
                AnnualReturn = reader.GetDecimal("annual_return"),
                TotalYears = reader.GetInt32("total_years"),
                FinalValue = reader.GetDecimal("final_value"),
                TotalContributed = reader.GetDecimal("total_contributed"),
                EstimatedProfit = reader.GetDecimal("estimated_profit"),
                SimulationDate = reader.GetDateTime("simulation_date")
            });
        }

        return list;
    }

    public int AddWithDetails(InvestmentSimulation simulation, List<ProjectionRow> details)
    {
        const string insertSimSql = @"
            INSERT INTO simulations
                (portfolio_id, initial_amount, monthly_contribution, annual_return, total_years, final_value, total_contributed, estimated_profit)
            VALUES
                (@portfolioId, @initialAmount, @monthlyContribution, @annualReturn, @totalYears, @finalValue, @totalContributed, @estimatedProfit);
            SELECT LAST_INSERT_ID();";

        const string insertDetailSql = @"
            INSERT INTO simulation_details
                (simulation_id, investment_year, starting_balance, annual_contribution, cumulative_capital, annual_profit, ending_balance)
            VALUES
                (@simulationId, @year, @startingBalance, @annualContribution, @cumulativeCapital, @annualProfit, @endingBalance);";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int simId;
            using (var cmd = new MySqlCommand(insertSimSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@portfolioId", simulation.PortfolioId);
                cmd.Parameters.AddWithValue("@initialAmount", simulation.InitialAmount);
                cmd.Parameters.AddWithValue("@monthlyContribution", simulation.MonthlyContribution);
                cmd.Parameters.AddWithValue("@annualReturn", simulation.AnnualReturn);
                cmd.Parameters.AddWithValue("@totalYears", simulation.TotalYears);
                cmd.Parameters.AddWithValue("@finalValue", simulation.FinalValue);
                cmd.Parameters.AddWithValue("@totalContributed", simulation.TotalContributed);
                cmd.Parameters.AddWithValue("@estimatedProfit", simulation.EstimatedProfit);
                simId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var row in details)
            {
                using var detailCmd = new MySqlCommand(insertDetailSql, conn, tx);
                detailCmd.Parameters.AddWithValue("@simulationId", simId);
                detailCmd.Parameters.AddWithValue("@year", row.Year);
                detailCmd.Parameters.AddWithValue("@startingBalance", row.StartingBalance);
                detailCmd.Parameters.AddWithValue("@annualContribution", row.AnnualContribution);
                detailCmd.Parameters.AddWithValue("@cumulativeCapital", row.CumulativeCapital);
                detailCmd.Parameters.AddWithValue("@annualProfit", row.AnnualProfit);
                detailCmd.Parameters.AddWithValue("@endingBalance", row.EndingBalance);
                detailCmd.ExecuteNonQuery();
            }

            tx.Commit();
            return simId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void ReplaceForPortfolio(int portfolioId, InvestmentSimulation simulation, List<ProjectionRow> details)
    {
        const string deleteOld = "DELETE FROM simulations WHERE portfolio_id = @portfolioId;";
        using (var conn = DatabaseConfig.CreateConnection())
        {
            conn.Open();
            using var cmd = new MySqlCommand(deleteOld, conn);
            cmd.Parameters.AddWithValue("@portfolioId", portfolioId);
            cmd.ExecuteNonQuery();
        }

        simulation.PortfolioId = portfolioId;
        AddWithDetails(simulation, details);
    }

    public List<RecentActivityItem> GetRecentActivities(int userId, int limit = 8)
    {
        const string sql = @"
            SELECT activity_type, description, activity_time FROM (
                SELECT 'ETF' AS activity_type,
                       CONCAT('ETF ditambahkan: ', ticker, ' — ', etf_name) AS description,
                       created_at AS activity_time
                FROM etfs
                UNION ALL
                SELECT 'Portfolio' AS activity_type,
                       CONCAT('Portofolio dibuat: ', p.portfolio_name, ' (', e.ticker, ')') AS description,
                       p.created_at AS activity_time
                FROM portfolios p
                INNER JOIN etfs e ON p.etf_id = e.etf_id
                WHERE p.user_id = @userId
                UNION ALL
                SELECT 'Simulation' AS activity_type,
                       CONCAT('Simulasi disimpan: ', e.ticker, ' (', s.total_years, ' thn, FV $', FORMAT(s.final_value, 2), ')') AS description,
                       s.simulation_date AS activity_time
                FROM simulations s
                INNER JOIN portfolios p ON s.portfolio_id = p.portfolio_id
                INNER JOIN etfs e ON p.etf_id = e.etf_id
                WHERE p.user_id = @userId
            ) activities
            ORDER BY activity_time DESC
            LIMIT @limit;";

        var list = new List<RecentActivityItem>();
        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@limit", limit);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RecentActivityItem
            {
                ActivityType = reader.GetString("activity_type"),
                Description = reader.GetString("description"),
                Timestamp = reader.GetDateTime("activity_time")
            });
        }

        return list;
    }
}
