using AutoMapper;
using ExpenseTracker.Application.DTOs.Category;
using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.DTOs.Wallet;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();

        CreateMap<Wallet, WalletDto>();
        CreateMap<CreateWalletDto, Wallet>();

        CreateMap<Transaction, TransactionDto>();
        CreateMap<CreateTransactionDto, Transaction>();
    }
}
