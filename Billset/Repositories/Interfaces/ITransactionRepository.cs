using Billset.Models.DTOs.Transaction;
using Billset.Models.DTOs.Transactions;

namespace Billset.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        public Task<TransactionDto?> GetById(Guid id);
        public Task<TransactionDto> Create(CreateTransactionDto transaction);
        public Task<List<TransactionDto>> GetAll();
        public Task<TransactionDto?> Update(Guid id, UpdateTransactionDto transaction);
        public Task<TransactionDto?> Delete(Guid id);
    }
}
