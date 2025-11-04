namespace MyBudgetApi.DTOs;
public record TransactionCreateDto
{
  public string Description { get; protected set; }
  public double Value { get; protected set; }
  public DateOnly Date { get; protected set; }
}