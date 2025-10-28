using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualSoftech.Backend.DTOs;
using VisualSoftech.Backend.Models;

namespace VisualSoftech.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ Authentication required
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadStudent([FromForm] StudentUploadDTO model)
        {
            if (model == null) return BadRequest("Invalid data");

            string photoPath = "";
            if (model.Photo != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Photo.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Photo.CopyToAsync(stream);
                }

                photoPath = "/uploads/" + fileName;
            }

            var student = new StudentMaster
            {
                Name = model.Name,
                Age = model.Age,
                Address = model.Address,
                StateId = model.StateId,
                Phone = model.Phone,
                PhotoPath = photoPath,
                CreatedAt = DateTime.Now
            };

            _context.StudentMasters.Add(student);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(model.SubjectsJson))
            {
                var subjects = System.Text.Json.JsonSerializer.Deserialize<List<SubjectDTO>>(model.SubjectsJson);
                foreach (var sub in subjects)
                {
                    _context.StudentDetails.Add(new StudentDetail
                    {
                        StudentId = student.StudentId,
                        SubjectName = sub.SubjectName
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Student created successfully!" });
        }


        // ✅ 1. Get all students (Publicly accessible)
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDTO>>> GetStudents()
        {
            var students = await _context.StudentMasters
                .Include(s => s.State)
                .Include(s => s.Subjects)
                .Select(s => new StudentDTO
                {
                    StudentId = s.StudentId,
                    Name = s.Name,
                    Age = s.Age,
                    Address = s.Address,
                    StateId = s.StateId,
                    StateName = s.State != null ? s.State.Name : null,
                    Phone = s.Phone,
                    PhotoPath = s.PhotoPath,
                    CreatedAt = s.CreatedAt,
                    Subjects = s.Subjects!.Select(sub => new SubjectDTO
                    {
                        DetailId = sub.DetailId,
                        SubjectName = sub.SubjectName
                    }).ToList()
                })
                .ToListAsync();

            return Ok(students);
        }

        // ✅ 2. Get student by ID (Publicly accessible)
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var s = await _context.StudentMasters
                .Include(s => s.State)
                .Include(s => s.Subjects)
                .Where(s => s.StudentId == id)
                .Select(s => new StudentDTO
                {
                    StudentId = s.StudentId,
                    Name = s.Name,
                    Age = s.Age,
                    Address = s.Address,
                    StateId = s.StateId,
                    StateName = s.State != null ? s.State.Name : null,
                    Phone = s.Phone,
                    PhotoPath = s.PhotoPath,
                    CreatedAt = s.CreatedAt,
                    Subjects = s.Subjects!.Select(sub => new SubjectDTO
                    {
                        DetailId = sub.DetailId,
                        SubjectName = sub.SubjectName
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (s == null)
                return NotFound(new { message = "Student not found" });

            return Ok(s);
        }

      
        [HttpPost]
        public async Task<IActionResult> AddStudent([FromBody] StudentMaster student)
        {
            if (student == null)
                return BadRequest("Invalid student data.");

            _context.StudentMasters.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Student added successfully",
                studentId = student.StudentId
            });
        }

        // ✅ 4. Update existing student (Admin only)
    
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentDTO studentDto)
        {
            var existing = await _context.StudentMasters
                .Include(s => s.Subjects)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (existing == null)
                return NotFound(new { message = "Student not found" });

            // ✅ Basic info update
            existing.Name = studentDto.Name;
            existing.Age = studentDto.Age;
            existing.Address = studentDto.Address;
            existing.StateId = studentDto.StateId;
            existing.Phone = studentDto.Phone;
            existing.PhotoPath = studentDto.PhotoPath;

            // ✅ Subjects update (replace old ones)
            if (studentDto.Subjects != null && studentDto.Subjects.Any())
            {
                _context.StudentDetails.RemoveRange(existing.Subjects);
                existing.Subjects = studentDto.Subjects.Select(sub => new StudentDetail
                {
                    SubjectName = sub.SubjectName,
                    StudentId = id
                }).ToList();
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Student updated successfully" });
        }


      
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.StudentMasters.FindAsync(id);
            if (student == null)
                return NotFound(new { message = "Student not found" });

            _context.StudentMasters.Remove(student);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Student deleted successfully" });
        }
    }
}
