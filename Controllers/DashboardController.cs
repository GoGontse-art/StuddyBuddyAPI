using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StuddyBuddy.Data;
using StuddyBuddy.Models.Dtos;
using Microsoft.EntityFrameworkCore;

using StuddyBuddy.Models;

namespace StuddyBuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        //mine-Gontse .S
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<DashboardDto> Get()
        {
            var now = DateTime.Now;

            var total = await _db.StudyTasks.CountAsync();
            var completed = await _db.StudyTasks.CountAsync(t => t.IsCompleted);
            var overdue = await _db.StudyTasks.CountAsync(t => !t.IsCompleted && t.Deadline.Date < now.Date);

            var percent = total == 0 ? 0 : Math.Round(completed * 100.0 / total, 1);

            var bySubject = await _db.Subjects
                .OrderBy(s => s.Name)
                .Select(s => new SubjectProgress(
                    s.Id,
                    s.Name,
                    s.Color,
                    s.Tasks.Count,
                    s.Tasks.Count(t => t.IsCompleted)))
                .ToListAsync();

            var dueSoon = await _db.StudyTasks
                .Include(t => t.Subject)
                .Where(t => !t.IsCompleted)
                .OrderBy(t => t.Deadline)
                .Take(5)
                .ToListAsync();
            //gONTSE.S
            var nextTest = await _db.StudyTests
                .Include(t => t.Subject)
                .Where(t => t.TestDate >= now)
                .OrderBy(t => t.TestDate)
                .FirstOrDefaultAsync();

            return new DashboardDto(total, completed, total - completed, overdue, percent, bySubject, dueSoon, nextTest);
        }
    }
}
