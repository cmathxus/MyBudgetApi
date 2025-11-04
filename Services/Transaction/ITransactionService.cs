using System.Transactions;
using MyBudgetApi.DTOs;

namespace MyBudgetApi.Services;
public interface ITransactionService
{
  public Task<ServiceResult<TransactionReadDto>> Create(int id, TransactionCreateDto transactionCreateDto);
  public Task<ServiceResult<TransactionReadDto>> ReadAll(int userId);
  public Task<ServiceResult<TransactionReadDto>> ReadById(int transactionId);
  public Task<ServiceResult<TransactionReadDto>> Update(int id, TransactionCreateDto updatedTransaction);
  public Task<ServiceResult<TransactionReadDto>> Delete(int id);

}