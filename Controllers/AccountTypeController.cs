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
    [Route("api/v1/account-type")]
    [ApiController]
    public class AccountTypeController : ControllerBase
    {
        private readonly Context _context;

        public AccountTypeController(Context context)
        {
            _context = context;
        }

        // GET: api/AccountTypeDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountTypeDTO>>> GetAccountType()
        {
            return await _context.AccountType.ToListAsync();
        }

        // GET: api/AccountTypeDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AccountTypeDTO>> GetAccountTypeDTO(int id)
        {
            var accountTypeDTO = await _context.AccountType.FindAsync(id);

            if (accountTypeDTO == null)
            {
                return NotFound();
            }

            return accountTypeDTO;
        }

        // PUT: api/AccountTypeDTO/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAccountTypeDTO(int id, AccountTypeDTO accountTypeDTO)
        {
            if (id != accountTypeDTO.Id)
            {
                return BadRequest();
            }

            _context.Entry(accountTypeDTO).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccountTypeDTOExists(id))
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

        // POST: api/AccountTypeDTO
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AccountTypeDTO>> PostAccountTypeDTO(AccountTypeDTO accountTypeDTO)
        {
            _context.AccountType.Add(accountTypeDTO);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAccountTypeDTO", new { id = accountTypeDTO.Id }, accountTypeDTO);
        }

        // DELETE: api/AccountTypeDTO/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccountTypeDTO(int id)
        {
            var accountTypeDTO = await _context.AccountType.FindAsync(id);
            if (accountTypeDTO == null)
            {
                return NotFound();
            }

            _context.AccountType.Remove(accountTypeDTO);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AccountTypeDTOExists(int id)
        {
            return _context.AccountType.Any(e => e.Id == id);
        }
    }
}
