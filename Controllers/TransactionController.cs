using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using MyBudgetApi.DTOs;
using MyBudgetApi.Services;

namespace MyBudgetApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TransactionController : ControllerBase
{
  private readonly ITransactionService _service;
  public TransactionController(ITransactionService service)
  {
    _service = service;
  }
  
  [HttpPost("{userId}/create")]
  public async Task<IActionResult> Create (int userId, [FromBody] TransactionCreateDto transaction)
  {
    await _service.Create(userId, transaction);

    return Ok();
  } 
}