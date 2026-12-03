
using StuddyBuddy.Models;

namespace StuddyBuddy.Models.Dtos
{
    public record SubjectProgress(int SubjectId, string Name, string Color, int Total, int Completed);

    public record DashboardDto(
        int Total,
        int Completed,
        int Pending,
        int Overdue,
        double PercentComplete,
        List<SubjectProgress> BySubject,
        List<StudyTask> DueSoon,
        StudyTest? NextTest);
}
