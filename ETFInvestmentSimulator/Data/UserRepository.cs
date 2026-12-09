using ETFInvestmentSimulator.Config;
using ETFInvestmentSimulator.Models;
using MySqlConnector;

namespace ETFInvestmentSimulator.Data;

public class UserRepository
{
    public User? GetDefaultUser()
    {
        const string sql = @"
            SELECT user_id, full_name, username, email, created_at
            FROM users
            ORDER BY user_id
            LIMIT 1;";

        using var conn = DatabaseConfig.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        int emailOrd = reader.GetOrdinal("email");
        return new User
        {
            Id = reader.GetInt32("user_id"),
            FullName = reader.GetString("full_name"),
            Username = reader.GetString("username"),
            Email = reader.IsDBNull(emailOrd) ? null : reader.GetString(emailOrd),
            CreatedAt = reader.GetDateTime("created_at")
        };
    }
}
