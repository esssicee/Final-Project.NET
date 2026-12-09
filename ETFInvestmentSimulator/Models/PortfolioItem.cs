namespace ETFInvestmentSimulator.Models;

public class PortfolioItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EtfId { get; set; }
    public string PortfolioName { get; set; } = string.Empty;
    public string EtfCode { get; set; } = string.Empty;
    public string EtfName { get; set; } = string.Empty;
    public decimal EtfPrice { get; set; }
    public decimal InvestmentAmount { get; set; }
    public decimal MonthlyContribution { get; set; }
    public int InvestmentYears { get; set; }
    public decimal ExpectedReturn { get; set; }
    public DateTime InvestmentDate { get; set; } = DateTime.Today;
    public DateTime CreatedAt { get; set; }

    public decimal TotalContributed => InvestmentAmount + (MonthlyContribution * InvestmentYears * 12);
}
