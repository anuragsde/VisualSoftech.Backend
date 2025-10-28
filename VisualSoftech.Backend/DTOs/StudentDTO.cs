namespace VisualSoftech.Backend.DTOs
{
    public class StudentDTO
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? Address { get; set; }
        public int StateId { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Only state name lena hai (poora object nahi)
        public string? StateName { get; set; }

        // Subjects ka sirf naam (list me)

        public List<SubjectDTO>? Subjects { get; set; }
    }
}
