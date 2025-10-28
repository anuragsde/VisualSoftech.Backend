using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualSoftech.Backend.DTOs;
using VisualSoftech.Backend.Models;

namespace VisualSoftech.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ All endpoints require authentication
    public class SubjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubjectsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ 1️⃣ GET: api/Subjects (Get all subjects with student name)
        [AllowAnonymous] // Publicly visible
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectDTO>>> GetAllSubjects()
        {
            var subjects = await _context.StudentDetails
                .Include(s => s.Student)
                .Select(sub => new SubjectDTO
                {
                    DetailId = sub.DetailId,
                    StudentId = sub.StudentId,
                    SubjectName = sub.SubjectName,
                    StudentName = sub.Student != null ? sub.Student.Name : "Unknown"
                })
                .ToListAsync();

            return Ok(subjects);
        }

        // ✅ 2️⃣ GET: api/Subjects/{id} (Get subject by ID)
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubjectById(int id)
        {
            var sub = await _context.StudentDetails
                .Include(s => s.Student)
                .Where(x => x.DetailId == id)
                .Select(x => new SubjectDTO
                {
                    DetailId = x.DetailId,
                    StudentId = x.StudentId,
                    SubjectName = x.SubjectName,
                    StudentName = x.Student != null ? x.Student.Name : "Unknown"
                })
                .FirstOrDefaultAsync();

            if (sub == null)
                return NotFound(new { message = $"Subject with ID {id} not found." });

            return Ok(sub);
        }

        // ✅ 3️⃣ POST: api/Subjects (Add a new subject) — Only Admin
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddSubject([FromBody] SubjectDTO dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Invalid data format." });

            var studentExists = await _context.StudentMasters.AnyAsync(s => s.StudentId == dto.StudentId);
            if (!studentExists)
                return BadRequest(new { message = $"Student with ID {dto.StudentId} does not exist." });

            var subject = new StudentDetail
            {
                StudentId = dto.StudentId,
                SubjectName = dto.SubjectName
            };

            _context.StudentDetails.Add(subject);
            await _context.SaveChangesAsync();

            dto.DetailId = subject.DetailId;

            return Ok(new
            {
                message = "Subject added successfully!",
                data = dto
            });
        }

        // ✅ 4️⃣ PUT: api/Subjects/{id} (Update subject) — Only Admin
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] SubjectDTO dto)
        {
            var existing = await _context.StudentDetails.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Subject with ID {id} not found." });

            existing.SubjectName = dto.SubjectName;
            existing.StudentId = dto.StudentId;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Subject updated successfully!" });
        }

        // ✅ 5️⃣ DELETE: api/Subjects/{id} (Delete subject) — Only Admin
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var sub = await _context.StudentDetails.FindAsync(id);
            if (sub == null)
                return NotFound(new { message = $"Subject with ID {id} not found." });

            _context.StudentDetails.Remove(sub);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Subject ID {id} deleted successfully!" });
        }
    }
}
