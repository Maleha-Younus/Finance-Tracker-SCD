//using System.Text.Json;
//using FinanceTracker.Models;

//namespace FinanceTracker.Data;

//public class FileTransactionRepository: ITransactionRepository
//{
//    private readonly string _filePath = "transactions.json";
//    private List<Transaction> _transactions = new ();

//    public FileTransactionRepository()
//    {
//        LoadData();
//    }

//    private void LoadData()
//    {
//        if (File.Exists(_filePath))
//        {

//            var json = File.ReadAllText(_filePath);
//            _transactions = JsonSerializer.Deserialize<List<Transaction>>(json)
//                    ?? new List<Transaction>();
//        }
//    }
//    public void Add(Transaction transaction)
//    {
//        transaction.Id = _transactions.Any() ? _transactions.Max(t => t.Id) + 1 : 1;
//        _transactions.Add(transaction);
//        SaveChanges();
//    }

//    public List<Transaction> GetAll() => _transactions;

//    public Transaction? GetById(int id) => _transactions.FirstOrDefault(t => t.Id == id);

//    public void Update(Transaction transaction)
//    {
//        throw new NotImplementedException();
//    }

//    public void Delete(int id)
//    {
//        throw new NotImplementedException();
//    }

//    public void SaveChanges()
//    {
//        var json =  JsonSerializer.Serialize(_transactions, new JsonSerializerOptions { WriteIndented = true });
//        File.WriteAllText(_filePath, json);
//    }
//}



using System.Text.Json;
using FinanceTracker.Models;

namespace FinanceTracker.Data;

public class FileTransactionRepository : ITransactionRepository
{
    // Refactoring: constant-like configuration value
    private readonly string _filePath = "transactions.json";

    // Optimization: in-memory cache (avoids repeated file reads)
    private List<Transaction> _transactions = new();

    public FileTransactionRepository()
    {
        LoadData();
    }

    // Defensive Programming: safe file loading
    private void LoadData()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                // Refactoring: create empty file state
                _transactions = new List<Transaction>();
                return;
            }

            var json = File.ReadAllText(_filePath);

            // Defensive Programming: handle corrupted JSON
            _transactions = JsonSerializer.Deserialize<List<Transaction>>(json)
                            ?? new List<Transaction>();
        }
        catch (Exception ex)
        {
            // Defensive Programming: prevent crash on file corruption
            Console.WriteLine($"Error loading data: {ex.Message}");

            _transactions = new List<Transaction>();
        }
    }

    public void Add(Transaction transaction)
    {
        // Defensive Programming: null check
        if (transaction == null)
            throw new ArgumentNullException(nameof(transaction));

        // Optimization: safe ID generation
        transaction.Id = _transactions.Any()
            ? _transactions.Max(t => t.Id) + 1
            : 1;

        _transactions.Add(transaction);

        SaveChanges();
    }

    // Optimization: return read-only copy to prevent external modification
    public List<Transaction> GetAll()
        => new List<Transaction>(_transactions);

    // Refactoring: safe retrieval
    public Transaction? GetById(int id)
        => _transactions.FirstOrDefault(t => t.Id == id);

    public void Update(Transaction transaction)
    {
        // Defensive Programming: not implemented yet
        throw new NotImplementedException(
            "Update method is not implemented yet.");
    }

    public void Delete(int id)
    {
        // Defensive Programming: not implemented yet
        throw new NotImplementedException(
            "Delete method is not implemented yet.");
    }

    // Optimization + Reliability: safe file writing
    public void SaveChanges()
    {
        try
        {
            var json = JsonSerializer.Serialize(
                _transactions,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            // Defensive Programming: prevent data loss crash
            Console.WriteLine($"Error saving data: {ex.Message}");
        }
    }
}