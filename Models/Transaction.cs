namespace MyBudgetApi.Models;

public class Transaction
{
  public int Id { get; protected set; }
  public string Description { get; protected set; }
  public double Value { get; protected set; }
  public DateOnly Date { get; protected set; }
  public int CategoryId { get; protected set; }
  public int UserId { get; protected set; }
}