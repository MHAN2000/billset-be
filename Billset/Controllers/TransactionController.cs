using Billset.Models.DTOs.Transaction;
using Billset.Models.DTOs.Transactions;
using Billset.Repositories.Implementations;
using Billset.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Billset.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionRepository transactionRepository;

        public TransactionController(ITransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<TransactionDto> transactions = await transactionRepository.GetAll();
            return Ok(transactions);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            TransactionDto? transaction = await transactionRepository.GetById(id);
            if (transaction == null) return NotFound();

            return Ok(transaction);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionDto request)
        {
            TransactionDto transaction = await transactionRepository.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateTransactionDto request)
        {
            TransactionDto? transaction = await transactionRepository.Update(id, request);
            if (transaction == null) return NotFound();

            return Ok(transaction);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            TransactionDto? transaction = await transactionRepository.Delete(id);
            if (transaction == null) return NotFound();

            return Ok(transaction);
        }
    }
}
