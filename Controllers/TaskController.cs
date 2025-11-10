using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/task
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tasktbl>>> GetTasks()
        {
            Console.WriteLine("Connected DB: " + _context.Database.GetDbConnection().ConnectionString);
            return await _context.Tasktbl.ToListAsync();
        }

        // ✅ GET: api/task/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tasktbl>> GetTask(int id)
        {
            var task = await _context.Tasktbl.FindAsync(id);

            if (task == null)
                return NotFound();

            return task;
        }

        // ✅ POST: api/task
        [HttpPost]
        public async Task<ActionResult<Tasktbl>> PostTask(Tasktbl task)
        {
            _context.Tasktbl.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        // ✅ PUT: api/task/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTask(int id, Tasktbl task)
        {
            if (id != task.Id)
                return BadRequest();

            _context.Entry(task).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tasktbl.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // ✅ DELETE: api/task/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasktbl.FindAsync(id);
            if (task == null)
                return NotFound();

            _context.Tasktbl.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
