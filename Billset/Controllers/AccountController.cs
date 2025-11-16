using Billset.Models.DTOs.Accounts;
using Billset.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Billset.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository accountRepository;

        public AccountController(IAccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<AccountDto> accounts = await accountRepository.GetAll();
            return Ok(accounts);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            AccountDto? acount = await accountRepository.GetById(id);
            if (acount == null) return NotFound();

            return Ok(acount);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountDto request)
        {
            AccountDto account = await accountRepository.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAccountDto request)
        {
            AccountDto? account = await accountRepository.Update(id, request);
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            AccountDto? account = await accountRepository.Delete(id);
            if (account == null) return NotFound();
            return Ok(account);
        }
    }
}
