using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using StuddyBuddy.Data;
using StuddyBuddy.Models;

namespace StuddyBuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        private readonly AppDbContext _db;

        public TestController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudyTest>>> GetAll([FromQuery] bool upcomingOnly = true)
        {
            var query = _db.StudyTests.Include(t => t.Subject).AsQueryable();

            if (upcomingOnly)
                query = query.Where(t => t.TestDate >= DateTime.Now);

            return await query.OrderBy(t => t.TestDate).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<StudyTest>> Create(StudyTest test)
        {
            if (!await _db.Subjects.AnyAsync(s => s.Id == test.SubjectId))
                return BadRequest("Subject does not exist.");

            test.Id = 0;
            test.Subject = null;

            _db.StudyTests.Add(test);
            await _db.SaveChangesAsync();
            return Ok(test);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var test = await _db.StudyTests.FindAsync(id);
            if (test is null) return NotFound();

            _db.StudyTests.Remove(test);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
