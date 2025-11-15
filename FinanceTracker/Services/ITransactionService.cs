using FinanceTracker.Models.Enums;

namespace FinanceTracker.Services;
using FinanceTracker.Models; 
    
public interface ITransactionService
{
    void AddTransaction(decimal amount, string description, TransactionType type, string category);
    List<Transaction> GetAllTransactions();
    List<Transaction> GetTransactionsByType(TransactionType type);
    decimal GetTotalBalance();
}