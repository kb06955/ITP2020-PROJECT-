using E_API.Data;
using E_API.model.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class AdminController : ControllerBase
    {
        private readonly EducoreContext _context;

        public AdminController(EducoreContext context)
        {
            _context = context;
        }

        // 📌 Get all students
        [HttpGet("students")]
        public IActionResult GetStudents()
        {
            return Ok(_context.Students.ToList());
        }

        // 📌 Get all lecturers
        [HttpGet("lecturers")]
        public IActionResult GetLecturers()
        {
            return Ok(_context.Lecturers.ToList());
        }

        // 📌 Get all courses
        [HttpGet("courses")]
        public IActionResult GetCourses()
        {
            return Ok(_context.Courses.Include(c => c.Modules).ToList());
        }

        // 📌 Add a course
        [HttpPost("add-course")]
        public IActionResult AddCourse([FromBody] string courseName)
        {
            var course = new Course { CourseName = courseName };
            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok(course);
        }

        // 📌 Delete a course
        [HttpDelete("delete-course/{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return NotFound("Course not found");

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return Ok("Course deleted successfully");
        }

        // 📌 Assign a lecturer to a course
        [HttpPost("assign-lecturer")]
        public IActionResult AssignLecturer(int lecturerId, int courseId)
        {
            var lecturer = _context.Lecturers.Include(l => l.Courses).FirstOrDefault(l => l.Id == lecturerId);
            var course = _context.Courses.Find(courseId);

            if (lecturer == null || course == null)
                return NotFound("Lecturer or Course not found");

            lecturer.Courses ??= new List<Course>();
            lecturer.Courses.Add(course);

            _context.SaveChanges();
            return Ok("Lecturer assigned to course successfully");
        }

        // 📌 Assign a student to a course
        [HttpPost("assign-student")]
        public IActionResult AssignStudent(int studentId, int courseId)
        {
            var student = _context.Students.Include(s => s.Courses).FirstOrDefault(s => s.Id == studentId);
            var course = _context.Courses.Find(courseId);

            if (student == null || course == null)
                return NotFound("Student or Course not found");

            student.Courses ??= new List<Course>();
            student.Courses.Add(course);

            _context.SaveChanges();
            return Ok("Student assigned to course successfully");
        }

        // 📌 List users by type
        [HttpGet("list-users")]
        public IActionResult ListUsers(string type)
        {
            if (type.ToLower() == "students")
                return Ok(_context.Students.ToList());

            if (type.ToLower() == "lecturers")
                return Ok(_context.Lecturers.ToList());

            return BadRequest("Invalid type. Use 'students' or 'lecturers'.");
        }
    }
}
