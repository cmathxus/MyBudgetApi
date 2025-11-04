using AutoMapper;
using MyBudgetApi.DTOs;
using MyBudgetApi.Repositories;
using MyBudgetApi.Models;

namespace MyBudgetApi.Services;

public class TransactionService
{
  private readonly ITransactionRepository _transactionRepository;
  private readonly IUserRepository _userRepository;
  private readonly IMapper _mapper;

  public TransactionService(ITransactionRepository transactionRepository,
                            IUserRepository userRepository,
                            IMapper mapper)
  {
    _transactionRepository = transactionRepository;
    _userRepository = userRepository;
    _mapper = mapper;
  }
  public async Task<ServiceResult<TransactionReadDto>> Create(int userId, TransactionCreateDto transactionCreateDto)
  {
    try
    {
      if (userId <= 0)
        return ServiceResult<TransactionReadDto>.Fail($"Id {userId} inválido!");

      var user = await _userRepository.ReadById(userId);

      if (user.CurrentBalance < transactionCreateDto.Value)
        return ServiceResult<TransactionReadDto>.Fail($"Saldo insuficiente, saldo atual: {user.CurrentBalance}");

      var transaction = _mapper.Map<Transaction>(transactionCreateDto);

      await _transactionRepository.Create(transaction);

      var transactionReadDto = _mapper.Map<TransactionReadDto>(transaction);

      return ServiceResult<TransactionReadDto>.Success(transactionReadDto);
    }
    catch (Exception ex)
    {
      return ServiceResult<TransactionReadDto>.Fail($"Erro ao criar usuário: {ex.Message}");
    }
  }
  public async Task<ServiceResult<TransactionReadDto>> ReadAll()
  {
    return null;
  }
  public async Task<ServiceResult<TransactionReadDto>> ReadById(int id)
  {
    return null;
  }
  public async Task<ServiceResult<TransactionReadDto>> Update(int id, TransactionCreateDto updatedTransaction)
  {
    return null;
  }
  public async Task<ServiceResult<TransactionReadDto>> Delete(int id)
  {
    return null;
  }
}
