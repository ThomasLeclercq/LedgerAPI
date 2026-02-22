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
    [Route("api/v1/entry")]
    [ApiController]
    public class EntryController : ControllerBase
    {
        private readonly Context _context;

        public EntryController(Context context)
        {
            _context = context;
        }

        // GET: api/EntryDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntryDTO>>> GetEntry()
        {
            return await _context.Entry.ToListAsync();
        }

        // GET: api/EntryDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntryDTO>> GetEntryDTO(int id)
        {
            var entryDTO = await _context.Entry.FindAsync(id);

            if (entryDTO == null)
            {
                return NotFound();
            }

            return entryDTO;
        }

        // POST: api/EntryDTO
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EntryDTO>> PostEntryDTO(EntryDTO entryDTO)
        {
            _context.Entry.Add(entryDTO);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEntryDTO", new { id = entryDTO.Id }, entryDTO);
        }
    }
}
