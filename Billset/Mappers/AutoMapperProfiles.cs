using AutoMapper;
using Billset.Models.Domain;
using Billset.Models.DTOs.Accounts;
using Billset.Models.DTOs.Categories;
using Billset.Models.DTOs.Transaction;
using Billset.Models.DTOs.Transactions;

namespace Billset.Mappers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Account, AccountDto>().ReverseMap();
            CreateMap<CreateAccountDto, Account>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>().ReverseMap();
            CreateMap<Transaction, TransactionDto>().ReverseMap();
            CreateMap<CreateTransactionDto, Transaction>().ReverseMap();
            CreateMap<UpdateTransactionDto, Transaction>().ReverseMap();
        }
    }
}
