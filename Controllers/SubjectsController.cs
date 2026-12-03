using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StuddyBuddy.Data;
using StuddyBuddy.Models;



namespace StuddyBuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        public readonly AppDbContext _db;

        public SubjectsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Subject>>> GetAll()=> await _db.Subjects.OrderBy(s => s.Name).ToListAsync();

        [HttpPost]
        public async Task<ActionResult<Subject>> Create(Subject subject)
        {
            subject.Id = 0;
            _db.Subjects.Add(subject);
            await _db.SaveChangesAsync();
            return Ok(subject);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var subject = await _db.Subjects.FindAsync(id);
            if (subject is null) return NotFound();

            _db.Subjects.Remove(subject);
            await _db.SaveChangesAsync();
            return NoContent();
        }

    }
}
