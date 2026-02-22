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
    [Route("api/v1/currency")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly Context _context;

        public CurrencyController(Context context)
        {
            _context = context;
        }

        // GET: api/CurrencyDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CurrencyDTO>>> GetCurrency()
        {
            return await _context.Currency.ToListAsync();
        }

        // GET: api/CurrencyDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CurrencyDTO>> GetCurrencyDTO(int id)
        {
            var currencyDTO = await _context.Currency.FindAsync(id);

            if (currencyDTO == null)
            {
                return NotFound();
            }

            return currencyDTO;
        }

        // PUT: api/CurrencyDTO/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCurrencyDTO(int id, CurrencyDTO currencyDTO)
        {
            if (id != currencyDTO.Id)
            {
                return BadRequest();
            }

            _context.Entry(currencyDTO).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CurrencyDTOExists(id))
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

        // POST: api/CurrencyDTO
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CurrencyDTO>> PostCurrencyDTO(CurrencyDTO currencyDTO)
        {
            _context.Currency.Add(currencyDTO);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCurrencyDTO", new { id = currencyDTO.Id }, currencyDTO);
        }

        // DELETE: api/CurrencyDTO/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCurrencyDTO(int id)
        {
            var currencyDTO = await _context.Currency.FindAsync(id);
            if (currencyDTO == null)
            {
                return NotFound();
            }

            _context.Currency.Remove(currencyDTO);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CurrencyDTOExists(int id)
        {
            return _context.Currency.Any(e => e.Id == id);
        }
    }
}
