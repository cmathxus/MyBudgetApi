using MyBudgetApi.Models;
using MyBudgetApi.Services;

namespace MyBudgetApi.Repositories;

public interface IUserRepository
{
  public Task Create(User user);
  public Task<List<User>> ReadAll();
  public Task<User> ReadById(int id);
  public Task<User> GetByUsername(string username);
  public Task Update(User user);
  public Task Delete(User user);
}