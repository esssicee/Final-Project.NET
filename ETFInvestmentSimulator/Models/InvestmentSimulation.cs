namespace ETFInvestmentSimulator.Models;

public class InvestmentSimulation
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public string EtfCode { get; set; } = string.Empty;
    public string EtfName { get; set; } = string.Empty;
    public decimal InitialAmount { get; set; }
    public decimal MonthlyContribution { get; set; }
    public decimal AnnualReturn { get; set; }
    public int TotalYears { get; set; }
    public decimal FinalValue { get; set; }
    public decimal TotalContributed { get; set; }
    public decimal EstimatedProfit { get; set; }
    public DateTime SimulationDate { get; set; }
}
