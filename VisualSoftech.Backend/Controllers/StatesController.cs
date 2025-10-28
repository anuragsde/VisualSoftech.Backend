using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualSoftech.Backend.DTOs;
using VisualSoftech.Backend.Models;

namespace VisualSoftech.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatesController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ 1. Get all states
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StateDTO>>> GetStates()
        {
            var states = await _context.States
                .Select(s => new StateDTO
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .ToListAsync();

            return Ok(states);
        }

        // ✅ 2. Get state by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetState(int id)
        {
            var state = await _context.States
                .Select(s => new StateDTO
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .FirstOrDefaultAsync(s => s.Id == id);

            if (state == null)
                return NotFound(new { message = "State not found" });

            return Ok(state);
        }

        // ✅ 3. Add new state
        [HttpPost]
        public async Task<IActionResult> AddState([FromBody] StateDTO stateDto)
        {
            if (string.IsNullOrWhiteSpace(stateDto.Name))
                return BadRequest(new { message = "State name is required" });

            var state = new State { Name = stateDto.Name };
            _context.States.Add(state);
            await _context.SaveChangesAsync();

            return Ok(new { message = "State added successfully" });
        }

        // ✅ 4. Update state
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateState(int id, [FromBody] StateDTO stateDto)
        {
            var existing = await _context.States.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "State not found" });

            existing.Name = stateDto.Name;
            await _context.SaveChangesAsync();

            return Ok(new { message = "State updated successfully" });
        }

        // ✅ 5. Delete state
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteState(int id)
        {
            var state = await _context.States.FindAsync(id);
            if (state == null)
                return NotFound(new { message = "State not found" });

            _context.States.Remove(state);
            await _context.SaveChangesAsync();

            return Ok(new { message = "State deleted successfully" });
        }
    }
}
