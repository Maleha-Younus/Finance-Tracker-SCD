namespace FinanceTracker.Models;

public class BudgetAlert
{
    public string Category { get; set; }
    public decimal Spent { get; set; }
    public decimal Limit { get; set; }
    public decimal OverBudget => Spent - Limit;
}