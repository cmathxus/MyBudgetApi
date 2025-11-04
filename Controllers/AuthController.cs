using Microsoft.AspNetCore.Mvc;
using MyBudgetApi.DTOs;

namespace MyBudgetApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly IAuthService _authService;

  public AuthController(IAuthService authService)
  {
    _authService = authService;
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginRequest request)
  {
    var token = await _authService.Login(request.Username, request.Password);
    if (token == null)
      return Unauthorized("Email ou senha inválidos");

    return Ok(new { token });
  }
}