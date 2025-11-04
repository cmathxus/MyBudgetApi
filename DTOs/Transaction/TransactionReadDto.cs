namespace MyBudgetApi.DTOs;
public record TransactionReadDto
{
  public string Description { get; protected set; }
  public double Value { get; protected set; }
  public DateOnly Date { get; protected set; }
}