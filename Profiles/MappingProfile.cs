using AutoMapper;
using MyBudgetApi.DTOs;
using MyBudgetApi.Models;

namespace MyBudgetApi.Profiles
{
  public class MappingProfile : Profile
  {
    public MappingProfile()
    {
      CreateMap<UserCreateDto, User>();
      CreateMap<User, UserReadDto>();

      CreateMap<TransactionCreateDto, Transaction>();
      CreateMap<Transaction, TransactionReadDto>();
    }
  }
}