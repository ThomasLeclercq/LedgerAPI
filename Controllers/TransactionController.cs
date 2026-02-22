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
    [Route("api/v1/transaction")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly Context _context;

        public TransactionController(Context context)
        {
            _context = context;
        }

        // GET: api/TransactionDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDTO>>> GetTransaction()
        {
            return await _context.Transaction.ToListAsync();
        }

        // GET: api/TransactionDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionDTO>> GetTransactionDTO(int id)
        {
            var transactionDTO = await _context.Transaction.FindAsync(id);

            if (transactionDTO == null)
            {
                return NotFound();
            }

            return transactionDTO;
        }

        // POST: api/TransactionDTO
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TransactionDTO>> PostTransactionDTO(TransactionDTO transactionDTO)
        {
            _context.Transaction.Add(transactionDTO);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTransactionDTO", new { id = transactionDTO.Id }, transactionDTO);
        }
    }
}
