namespace ETFInvestmentSimulator.Models;

public class Etf
{
    public int Id { get; set; }
    public string EtfCode { get; set; } = string.Empty;
    public string EtfName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Provider { get; set; }
    public decimal Price { get; set; }
    public decimal AnnualReturn { get; set; }
    public decimal ExpenseRatio { get; set; }
    public DateTime CreatedAt { get; set; }

    public string DisplayLabel => $"{EtfCode} — {EtfName}";
}
