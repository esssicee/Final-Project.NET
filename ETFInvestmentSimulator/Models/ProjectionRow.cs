namespace ETFInvestmentSimulator.Models;

public class ProjectionRow
{
    public int Year { get; set; }
    public decimal StartingBalance { get; set; }
    public decimal AnnualContribution { get; set; }
    public decimal CumulativeCapital { get; set; }
    public decimal AnnualProfit { get; set; }
    public decimal CumulativeProfit { get; set; }
    public decimal EndingBalance { get; set; }
}

public class RecentActivityItem
{
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
