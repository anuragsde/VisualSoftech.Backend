namespace VisualSoftech.Backend.DTOs
{
    public class SubjectDTO
    {
        public int DetailId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
    }
}
