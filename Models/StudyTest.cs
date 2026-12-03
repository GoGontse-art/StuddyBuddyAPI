using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StuddyBuddy.Models
{
    public class StudyTest
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public DateTime TestDate { get; set; }

        public int SubjectId { get; set; }

        public Subject? Subject { get; set; }


    }
}
