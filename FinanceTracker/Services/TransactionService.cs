//using FinanceTracker.Data;
//using FinanceTracker.Models;
//using FinanceTracker.Models.Enums;

//namespace FinanceTracker.Services;

//public class TransactionService: ITransactionService
//{ 
//    private readonly ITransactionRepository  _transactionRepository;

//    public TransactionService(ITransactionRepository transactionRepository)
//    {
//        _transactionRepository = transactionRepository;    
//    }
//    public void AddTransaction(decimal amount, string description, TransactionType type, string category)
//    {
//        Transaction transaction = new Transaction()
//        {
//            Amount = amount,
//            Description = description,
//            Category = category,
//            Type = type,
//            Date = DateTime.Now
//        };
//        _transactionRepository.Add(transaction);
//    }

//    public List<Transaction> GetAllTransactions() => _transactionRepository.GetAll();

//    public List<Transaction> GetTransactionsByType(TransactionType type) => _transactionRepository.GetAll().Where(t => t.Type == type).ToList();

//    public decimal GetTotalBalance()
//    {
//        var transactions = _transactionRepository.GetAll();
//        var income = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
//        var expenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
//        return income - expenses;
//    }

//}


using FinanceTracker.Data;
using FinanceTracker.Models;
using FinanceTracker.Models.Enums;

namespace FinanceTracker.Services;

public class TransactionService : ITransactionService
{
    // SOLID (Dependency Injection)
    // Refactoring: depends on abstraction, not concrete class
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        // Defensive Programming: null check
        _transactionRepository = transactionRepository
            ?? throw new ArgumentNullException(nameof(transactionRepository));
    }

    // Refactoring: clean separation of object creation
    public void AddTransaction(
        decimal amount,
        string description,
        TransactionType type,
        string category)
    {
        // Defensive Programming: input validation
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than 0");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be empty");

        // Refactoring: object initialization (clean + readable)
        Transaction transaction = new Transaction
        {
            Amount = amount,
            Description = description.Trim(),
            Category = category.Trim(),
            Type = type,
            Date = DateTime.Now
        };

        _transactionRepository.Add(transaction);
    }

    // Optimization: direct pass-through method (clean code)
    public List<Transaction> GetAllTransactions()
        => _transactionRepository.GetAll();

    // Refactoring + Optimization: filtering in memory once
    public List<Transaction> GetTransactionsByType(TransactionType type)
    {
        var transactions = _transactionRepository.GetAll();

        return transactions
            .Where(t => t.Type == type)
            .ToList();
    }

    // Optimization: single-pass calculation (improved readability)
    public decimal GetTotalBalance()
    {
        var transactions = _transactionRepository.GetAll();

        decimal income = 0;
        decimal expenses = 0;

        // Optimization: single loop instead of multiple LINQ queries
        foreach (var t in transactions)
        {
            if (t.Type == TransactionType.Income)
                income += t.Amount;
            else if (t.Type == TransactionType.Expense)
                expenses += t.Amount;
        }

        return income - expenses;
    }
}