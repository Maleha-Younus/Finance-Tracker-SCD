using System.Text.Json;
using FinanceTracker.Models;

namespace FinanceTracker.Data;

public class FileTransactionRepository: ITransactionRepository
{
    private readonly string _filePath = "transactions.json";
    private List<Transaction> _transactions = new ();

    public FileTransactionRepository()
    {
        LoadData();
    }

    private void LoadData()
    {
        if (File.Exists(_filePath))
        {
            
            var json = File.ReadAllText(_filePath);
            _transactions = JsonSerializer.Deserialize<List<Transaction>>(json)
                    ?? new List<Transaction>();
        }
    }
    public void Add(Transaction transaction)
    {
        transaction.Id = _transactions.Any() ? _transactions.Max(t => t.Id) + 1 : 1;
        _transactions.Add(transaction);
        SaveChanges();
    }

    public List<Transaction> GetAll() => _transactions;

    public Transaction? GetById(int id) => _transactions.FirstOrDefault(t => t.Id == id);
    
    public void Update(Transaction transaction)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public void SaveChanges()
    {
        var json =  JsonSerializer.Serialize(_transactions, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}