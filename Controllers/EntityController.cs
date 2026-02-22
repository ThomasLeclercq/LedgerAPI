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
    [Route("api/v1/entity")]
    [ApiController]
    public class EntityController : ControllerBase
    {
        private readonly Context _context;

        public EntityController(Context context)
        {
            _context = context;
        }

        // GET: api/EntityDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntityDTO>>> GetEntity()
        {
            return await _context.Entity.ToListAsync();
        }

        // GET: api/EntityDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntityDTO>> GetEntity(int id)
        {
            var entityDTO = await _context.Entity.FindAsync(id);

            if (entityDTO == null)
            {
                return NotFound();
            }

            return entityDTO;
        }

        // PUT: api/EntityDTO/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEntity(int id, EntityDTO entityDTO)
        {
            if (id != entityDTO.Id)
            {
                return BadRequest();
            }

            _context.Entry(entityDTO).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EntityDTOExists(id))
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

        // POST: api/EntityDTO
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EntityDTO>> PostEntity(EntityDTO entityDTO)
        {
            _context.Entity.Add(entityDTO);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEntity", new { id = entityDTO.Id }, entityDTO);
        }

        // DELETE: api/EntityDTO/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEntity(int id)
        {
            var entityDTO = await _context.Entity.FindAsync(id);
            if (entityDTO == null)
            {
                return NotFound();
            }

            _context.Entity.Remove(entityDTO);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EntityDTOExists(int id)
        {
            return _context.Entity.Any(e => e.Id == id);
        }
    }
}
