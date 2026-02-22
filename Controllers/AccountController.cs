using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LedgerAPI.Data;
using LedgerAPI.Models.DTO;

namespace LedgerAPI.Controllers
{
    [Route("api/v1/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly Context _context;

        public AccountController(Context context)
        {
            _context = context;
        }

        // GET: api/AccountDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountDTO>>> GetAccount()
        {
            return await _context.Account.ToListAsync();
        }

        // GET: api/AccountDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AccountDTO>> GetAccountDTO(int id)
        {
            var accountDTO = await _context.Account.FindAsync(id);

            if (accountDTO == null)
            {
                return NotFound();
            }

            return accountDTO;
        }

        // PUT: api/AccountDTO/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAccountDTO(int id, AccountDTO accountDTO)
        {
            if (id != accountDTO.Id)
            {
                return BadRequest();
            }

            _context.Entry(accountDTO).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccountDTOExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/AccountDTO
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AccountDTO>> PostAccountDTO(AccountDTO accountDTO)
        {
            _context.Account.Add(accountDTO);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAccountDTO", new { id = accountDTO.Id }, accountDTO);
        }

        // DELETE: api/AccountDTO/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccountDTO(int id)
        {
            var accountDTO = await _context.Account.FindAsync(id);
            if (accountDTO == null)
            {
                return NotFound();
            }

            _context.Account.Remove(accountDTO);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AccountDTOExists(int id)
        {
            return _context.Account.Any(e => e.Id == id);
        }
    }
}
