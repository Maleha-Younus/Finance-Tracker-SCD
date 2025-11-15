using FinanceTracker.Models.Enums;

namespace FinanceTracker.Models;

public class Transaction
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }
    public TransactionType Type { get; set; }
    public string Category { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime CreatedAt {get; set;}

    public Transaction()
    {
        CreatedAt = DateTime.Now;
    }
}