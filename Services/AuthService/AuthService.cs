using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using MyBudgetApi.DTOs;
using MyBudgetApi.Models;
using MyBudgetApi.Repositories;

namespace MyBudgetApi.Services;

public class AuthService : IAuthService
{
  private readonly IUserRepository _userRepository;
  private readonly IPasswordHasher<User> _passwordHasher;
  private readonly JwtService _jwtService;

  public AuthService(IUserRepository userRepository,
                     IPasswordHasher<User> passwordHasher,
                     JwtService jwtService)
  {
    _userRepository = userRepository;
    _passwordHasher = passwordHasher;
    _jwtService = jwtService;
  }

  public async Task<string?> Login(string username, string password)
  {
    var user = await _userRepository.GetByUsername(username);
    if (user == null) return null;

    var result = _passwordHasher.VerifyHashedPassword(user, user.HashedPassword, password);
    if (result == PasswordVerificationResult.Failed) return null;

    return _jwtService.GenerateJwtToken(user);
  }
}