using MyBudgetApi.Models;

namespace MyBudgetApi.Repositories;

public interface ITransactionRepository
{
  public Task Create(Transaction transaction);
  public Task<List<Transaction>> ReadAll();
  public Task<Transaction> ReadById(int id);
  public Task Update(Transaction transaction);
  public Task Delete(Transaction transaction);
}