using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using StuddyBuddy.Data;
using StuddyBuddy.Models;


namespace StuddyBuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TasksController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudyTask>>> GetAll(
            [FromQuery] bool? completed, //[FromQuery] tells ASP.NET Core to get the value from the URL's query string.
            [FromQuery] int? subjectId)
        {
            var query = _db.StudyTasks.Include(t => t.Subject).AsQueryable();//Eager loading means retrieving related data together with the main data.
                                                                             //treat the database query as an IQueryable,allows you to build a query gradually before executing it.
            if (completed.HasValue)
                query = query.Where(t => t.IsCompleted == completed.Value);

            if (subjectId.HasValue)
                query = query.Where(t => t.SubjectId == subjectId.Value);

            return await query
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => t.Deadline)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudyTask>> GetById(int id)
        {
            var task = await _db.StudyTasks.Include(t => t.Subject).FirstOrDefaultAsync(t => t.Id == id);
            return task is null ? NotFound() : task;
        }

        [HttpPost]
        public async Task<ActionResult<StudyTask>> Create(StudyTask task)
        {
            if (!await _db.Subjects.AnyAsync(s => s.Id == task.SubjectId))
                return BadRequest("Subject does not exist.");

            task.Id = 0;
            task.Subject = null;
            task.IsCompleted = false;
            task.CompletedAt = null;

            _db.StudyTasks.Add(task);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, StudyTask input)
        {
            var task = await _db.StudyTasks.FindAsync(id);
            if (task is null) return NotFound();

            if (!await _db.Subjects.AnyAsync(s => s.Id == input.SubjectId))
                return BadRequest("Subject does not exist.");

            task.Title = input.Title;
            task.Description = input.Description;
            task.Deadline = input.Deadline;
            task.Priority = input.Priority;
            task.SubjectId = input.SubjectId;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{id:int}/toggle")]
        public async Task<ActionResult<StudyTask>> Toggle(int id)
        {
            var task = await _db.StudyTasks.Include(t => t.Subject).FirstOrDefaultAsync(t => t.Id == id);
            if (task is null) return NotFound();

            task.IsCompleted = !task.IsCompleted;
            task.CompletedAt = task.IsCompleted ? DateTime.Now : null;

            await _db.SaveChangesAsync();
            return task;
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _db.StudyTasks.FindAsync(id);
            if (task is null) return NotFound();

            _db.StudyTasks.Remove(task);
            await _db.SaveChangesAsync();
            return NoContent();
        }


    }


}
