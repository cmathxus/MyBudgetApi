using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using MyBudgetApi.Models;
using MyBudgetApi.Persistence;

namespace MyBudgetApi.Repositories;

public class UserRepository : IUserRepository
{
  private readonly BudgetContext _context;

  public UserRepository (BudgetContext context)
  {
    _context = context;   
  }

  public async Task Create(User user)
  {
    await _context.Users.AddAsync(user);
    await _context.SaveChangesAsync();
  }
  public async Task<List<User>> ReadAll()
  {
    return _context.Users
    .OrderBy(u => u.Name)
    .ToList();
  }
  public async Task<User> ReadById(int id)
  {
    return await _context.Users.FindAsync(id);
  }
  
  public async Task<User> GetByUsername (string username)
  {
    return await _context.Users.FirstOrDefaultAsync(x => x.Name == username);
  }
  public async Task Update(User user)
  {
    await _context.Users.AddAsync(user);
    await _context.SaveChangesAsync();
  }
  public async Task Delete(User user)
  {
    _context.Users.Remove(user);
    await _context.SaveChangesAsync();
  }
}