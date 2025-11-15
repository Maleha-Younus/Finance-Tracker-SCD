using FinanceTracker.Data;
using FinanceTracker.Models;
using FinanceTracker.Models.Enums;

namespace FinanceTracker.Services;

public class TransactionService: ITransactionService
{ 
    private readonly ITransactionRepository  _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;    
    }
    public void AddTransaction(decimal amount, string description, TransactionType type, string category)
    {
        Transaction transaction = new Transaction()
        {
            Amount = amount,
            Description = description,
            Category = category,
            Type = type,
            Date = DateTime.Now
        };
        _transactionRepository.Add(transaction);
    }

    public List<Transaction> GetAllTransactions() => _transactionRepository.GetAll();
    
    public List<Transaction> GetTransactionsByType(TransactionType type) => _transactionRepository.GetAll().Where(t => t.Type == type).ToList();

    public decimal GetTotalBalance()
    {
        var transactions = _transactionRepository.GetAll();
        var income = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var expenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        return income - expenses;
    }
    
}