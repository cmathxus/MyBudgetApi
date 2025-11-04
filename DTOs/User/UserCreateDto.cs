namespace MyBudgetApi.DTOs;

public record UserCreateDto
{
  public string Name { get; protected set; }
  public string Email { get; protected set; }
  public string Password { get; protected set; }
  public double CurrentBalance { get; protected set; }
}