namespace MyBudgetApi.Models;

public class User
{
  public int Id { get; protected set; }
  public string Name { get; protected set; }
  public string Email { get; protected set; }
  public string HashedPassword { get; protected set; }
  public double CurrentBalance { get; protected set; }
}