using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace StuddyBuddy.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Color { get; set; } = "#4f46e5";

        [JsonIgnore]
        public List<StudyTask> Tasks { get; set; } = new();

        [JsonIgnore]
        public List<StudyTest> Tests { get; set; } = new();
    }
}
