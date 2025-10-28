using System.Text.Json.Serialization;

namespace VisualSoftech.Backend.Models
{
    public class StudentDetail
    {
        public int DetailId { get; set; }
        public int StudentId { get; set; }
        public string SubjectName { get; set; } = string.Empty;

        [JsonIgnore]
        public StudentMaster? Student { get; set; }
    }
}
