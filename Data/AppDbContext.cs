
using Microsoft.EntityFrameworkCore;
namespace StuddyBuddy.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Models.Subject> Subjects { get; set; } = null!;
        public DbSet<Models.StudyTask> StudyTasks { get; set; } = null!;
        public DbSet<Models.StudyTest> StudyTests { get; set; } = null!;
    }
}
