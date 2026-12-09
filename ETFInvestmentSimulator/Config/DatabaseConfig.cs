using System.Text.Json;
using MySqlConnector;

namespace ETFInvestmentSimulator.Config;

/// <summary>
/// Menyimpan konfigurasi dan factory koneksi database MySQL.
/// Membaca file opsional dbconfig.json jika tersedia, atau memakai nilai default.
/// </summary>
public static class DatabaseConfig
{
    public sealed class Settings
    {
        public string Server { get; set; } = "127.0.0.1";
        public uint Port { get; set; } = 3306;
        public string Database { get; set; } = "etf_investment_simulator";
        public string UserId { get; set; } = "root";
        public string Password { get; set; } = "";
    }

    private static Settings? _cachedSettings;

    public static Settings CurrentSettings
    {
        get
        {
            if (_cachedSettings is not null)
                return _cachedSettings;

            _cachedSettings = LoadSettings();
            return _cachedSettings;
        }
    }

    public static void Reload()
    {
        _cachedSettings = LoadSettings();
    }

    private static Settings LoadSettings()
    {
        try
        {
            string configPath = Path.Combine(AppContext.BaseDirectory, "dbconfig.json");
            if (File.Exists(configPath))
            {
                string json = File.ReadAllText(configPath);
                var parsed = JsonSerializer.Deserialize<Settings>(json);
                if (parsed is not null)
                    return parsed;
            }
        }
        catch
        {
            // Fallback ke default jika dbconfig.json tidak valid
        }

        return new Settings();
    }

    public static string ConnectionString
    {
        get
        {
            var s = CurrentSettings;
            var builder = new MySqlConnectionStringBuilder
            {
                Server = s.Server,
                Port = s.Port,
                Database = s.Database,
                UserID = s.UserId,
                Password = s.Password,
                CharacterSet = "utf8mb4",
                SslMode = MySqlSslMode.Preferred
            };
            return builder.ConnectionString;
        }
    }

    /// <summary>
    /// Membuat instance MySqlConnection baru (belum dibuka).
    /// </summary>
    public static MySqlConnection CreateConnection()
    {
        return new MySqlConnection(ConnectionString);
    }

    /// <summary>
    /// Menguji apakah aplikasi dapat terhubung ke database MySQL.
    /// </summary>
    public static bool TestConnection(out string message)
    {
        try
        {
            using var conn = CreateConnection();
            conn.Open();
            message = $"Terhubung ke database '{CurrentSettings.Database}' di {CurrentSettings.Server}:{CurrentSettings.Port}.";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal terhubung ke MySQL ({CurrentSettings.Database}): {ex.Message}";
            return false;
        }
    }
}
