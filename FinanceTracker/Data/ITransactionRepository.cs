using FinanceTracker.Models;
namespace FinanceTracker.Data;

public interface ITransactionRepository
{
    void Add (Transaction transaction);
    List<Transaction> GetAll();
    Transaction? GetById(int id);
    void Update(Transaction transaction);
    void Delete(int id);
    void SaveChanges();
}