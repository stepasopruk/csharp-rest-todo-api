using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly TodoContext _context;

        public TodosController(TodoContext context)
        {
            _context = context;
        }

        // GET: api/todos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
        {
            return await _context.Todos.AsNoTracking().ToListAsync();
        }

        // GET: api/todos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> Get(int id)
        {
            var item = await _context.Todos.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        // POST: api/todos
        [HttpPost]
        public async Task<ActionResult<TodoItem>> Create([FromBody] TodoItem dto)
        {
            _context.Todos.Add(dto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        // PUT: api/todos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TodoItem dto)
        {
            if (id != dto.Id) return BadRequest();

            var exists = await _context.Todos.AnyAsync(t => t.Id == id);
            if (!exists) return NotFound();

            _context.Entry(dto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/todos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Todos.FindAsync(id);
            if (item == null) return NotFound();

            _context.Todos.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
