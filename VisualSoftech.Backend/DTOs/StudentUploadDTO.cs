using Microsoft.AspNetCore.Http;

namespace VisualSoftech.Backend.DTOs
{
    public class StudentUploadDTO
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string? Address { get; set; }
        public int StateId { get; set; }
        public string Phone { get; set; } = "";
        public IFormFile? Photo { get; set; }
        public string? SubjectsJson { get; set; }
    }
}
