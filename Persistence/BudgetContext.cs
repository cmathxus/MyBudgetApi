using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MyBudgetApi.Models;

namespace MyBudgetApi.Persistence;

public class BudgetContext : DbContext
{
  public BudgetContext(DbContextOptions<BudgetContext> options) 
      : base(options){ }
  public DbSet<User> Users { get; set; }
  public DbSet<Category> Categories { get; set; }
  public DbSet<Transaction> Transactions { get; set; }

}

