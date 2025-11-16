using Billset.Models.Domain;
using Billset.Models.DTOs.Accounts;

namespace Billset.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        Task<List<AccountDto>> GetAll();
        Task<AccountDto?> GetById(Guid id);
        Task<AccountDto> Create(CreateAccountDto account);
        Task<AccountDto?> Update(Guid id, UpdateAccountDto account);
        Task<AccountDto?> Delete(Guid id);
    }
}
