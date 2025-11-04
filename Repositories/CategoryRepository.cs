using MyBudgetApi.Models;
using MyBudgetApi.Persistence;

namespace MyBudgetApi.Repositories;

public class CategoryRepository : ICategoryRepository
{
  private readonly BudgetContext _context;

  public CategoryRepository(BudgetContext context)
  {
    _context = context;
  }

  public async Task Create(Category category)
  {
    await _context.Categories.AddAsync(category);
    await _context.SaveChangesAsync();
  }
  public async Task<List<Category>> ReadAll()
  {
    return _context.Categories
    .OrderBy(u => u.Name)
    .ToList();
  }
  public async Task<Category> ReadById(int id)
  {
    return await _context.Categories.FindAsync(id);
  }
  public async Task Update(Category category)
  {
    await _context.Categories.AddAsync(category);
    await _context.SaveChangesAsync();
  }
  public async Task Delete(Category category)
  {
    _context.Categories.Remove(category);
    await _context.SaveChangesAsync();
  }
}