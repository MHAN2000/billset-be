using AutoMapper;
using Billset.Db;
using Billset.Models.Domain;
using Billset.Models.DTOs.Accounts;
using Billset.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Billset.Repositories.Implementations
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BillsetDbContext context;
        private readonly IMapper mapper;

        public AccountRepository(BillsetDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }
        public async Task<AccountDto> Create(CreateAccountDto createAccountDto)
        {
            Account account = mapper.Map<Account>(createAccountDto);
            await context.Accounts.AddAsync(account);
            await context.SaveChangesAsync();

            AccountDto accountDto = mapper.Map<AccountDto>(account);
            return accountDto;
        }

        public async Task<AccountDto?> Delete(Guid id)
        {
            Account? account = await context.Accounts.FindAsync(id);
            if (account == null) return null;
            account.DeletedAt = DateTime.Now;
            await context.SaveChangesAsync();
            AccountDto accountDto = mapper.Map<AccountDto>(account);
            return accountDto;
        }

        public async Task<List<AccountDto>> GetAll()
        {
            List<Account> accounts = await context.Accounts.ToListAsync();
            List<AccountDto> accountsDto = mapper.Map<List<AccountDto>>(accounts);

            return accountsDto;
        }

        public async Task<AccountDto?> GetById(Guid id)
        {
            Account? account = await context.Accounts.FindAsync(id);
            AccountDto? accountDto = mapper.Map<AccountDto>(account);
            return accountDto;
        }

        public async Task<AccountDto?> Update(Guid id, UpdateAccountDto account)
        {
            Account? foundAccount = await context.Accounts.FindAsync(id);
            if (foundAccount == null) return null;

            foundAccount.Name = account.Name;

            await context.SaveChangesAsync();
            AccountDto accountDto = mapper.Map<AccountDto>(foundAccount);
            return accountDto;
        }
    }
}
