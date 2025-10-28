namespace VisualSoftech.Backend.Models
{
    public class StudentMaster
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? Address { get; set; }
        public int StateId { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public State? State { get; set; }
        public ICollection<StudentDetail>? Subjects { get; set; }
    }
}
