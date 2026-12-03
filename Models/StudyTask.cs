using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StuddyBuddy.Models
{
    public class StudyTask
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public DateTime Deadline { get; set; }

        public Priority Priority { get; set; } = Priority.Medium;

        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }

        public int SubjectId { get; set; }

        public Subject? Subject { get; set; }
    }
}
