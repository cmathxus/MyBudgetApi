using MyBudgetApi.Models;

namespace MyBudgetApi.Repositories;

public interface ICategoryRepository
{
  public Task Create(Category category);
  public Task<List<Category>> ReadAll();
  public Task<Category> ReadById(int id);
  public Task Update(Category category);
  public Task Delete(Category category);
}