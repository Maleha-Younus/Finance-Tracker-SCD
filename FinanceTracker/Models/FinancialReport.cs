namespace FinanceTracker.Models;

public class FinancialReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal Balance => TotalIncome - TotalExpenses;
    public Dictionary<string, decimal> CategoryExpenses {get; set;}
    public Dictionary<string, decimal> CategoryIncomes {get; set;}
    public List<BudgetAlert> BudgetAlerts {get; set;}

    public FinancialReport()
    {
        CategoryExpenses = new Dictionary<string, decimal>();
        CategoryIncomes = new Dictionary<string, decimal>();
        BudgetAlerts = new List<BudgetAlert>();
    }
}