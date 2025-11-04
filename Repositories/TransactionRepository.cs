using MyBudgetApi.Models;
using MyBudgetApi.Persistence;

namespace MyBudgetApi.Repositories;

public class TransactionRepository : ITransactionRepository
{
  private readonly BudgetContext _context;

  public TransactionRepository(BudgetContext context)
  {
    _context = context;
  }

  public async Task Create(Transaction Transaction)
  {
    await _context.Transactions.AddAsync(Transaction);
    await _context.SaveChangesAsync();
  }
  public async Task<List<Transaction>> ReadAll()
  {
    return _context.Transactions
    .OrderBy(u => u.Date)
    .ToList();
  }
  public async Task<Transaction> ReadById(int id)
  {
    return await _context.Transactions.FindAsync(id);
  }
  public async Task Update(Transaction Transaction)
  {
    await _context.Transactions.AddAsync(Transaction);
    await _context.SaveChangesAsync();
  }
  public async Task Delete(Transaction Transaction)
  {
    _context.Transactions.Remove(Transaction);
    await _context.SaveChangesAsync();
  }
}