using AutoMapper;
using Billset.Db;
using Billset.Models.Domain;
using Billset.Models.DTOs.Transaction;
using Billset.Models.DTOs.Transactions;
using Billset.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Billset.Repositories.Implementations
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly BillsetDbContext context;
        private readonly IMapper mapper;

        public TransactionRepository(BillsetDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<List<TransactionDto>> GetAll()
        {
            List<Transaction> transactions = await context.Transactions.Include(x => x.Category).Include(x => x.Account).ToListAsync();
            List<TransactionDto> transactionsDtos = mapper.Map<List<TransactionDto>>(transactions);

            return transactionsDtos;
        }

        public async Task<TransactionDto> Create(CreateTransactionDto createTransactionDto)
        {
            Transaction transaction = mapper.Map<Transaction>(createTransactionDto);
            await context.Transactions.AddAsync(transaction);
            await context.SaveChangesAsync();

            TransactionDto transactionDto = mapper.Map<TransactionDto>(transaction);
            return transactionDto;
        }

        public async Task<TransactionDto?> GetById(Guid id)
        {
            Transaction? transaction = await context.Transactions.Include(x => x.Category).Include(x => x.Account).FirstOrDefaultAsync(x => x.Id == id);
            if (transaction == null) return null;

            TransactionDto transactionDto = mapper.Map<TransactionDto>(transaction);
            return transactionDto;

        }

        public async Task<TransactionDto?> Update(Guid id, UpdateTransactionDto transaction)
        {
            Transaction? foundTransaction = await context.Transactions.FindAsync(id);
            if (foundTransaction == null) return null;

            mapper.Map(transaction, foundTransaction);

            await context.SaveChangesAsync();
            TransactionDto transactionDto = mapper.Map<TransactionDto>(foundTransaction);
            return transactionDto;
        }

        public async Task<TransactionDto?> Delete(Guid id)
        {
            Transaction? foundTransaction = await context.Transactions.FindAsync(id);
            if (foundTransaction == null) return null;

            foundTransaction.DeletedAt = DateTime.Now;
            await context.SaveChangesAsync();

            TransactionDto transactionDto = mapper.Map<TransactionDto>(foundTransaction);
            return transactionDto;
        }
    }
}
