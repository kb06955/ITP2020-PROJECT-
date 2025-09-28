using E_API.Data;
using E_API.model.Dtos;
using E_API.model.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly EducoreContext _context;

        public StudentController(EducoreContext context)
        {
            _context = context;
        }
          [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(_context.Students.ToList());
        }
        [HttpPost]
        public IActionResult AddStudent([FromBody] StudentDto dto)
        {
            var student = new Student
            {
                StudentNumber = IdGenerator.GenerateStudentNumber(),
                Name = dto.Name,
                Surname = dto.Surname,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                HomeAddress = dto.HomeAddress,
                EmailAddress = dto.EmailAddress,
                PhoneNumber = dto.PhoneNumber
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);
        }
        [HttpGet("search")]
        public IActionResult SearchStudents(string? studentNumber, string? name, string? surname)
        {
            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(studentNumber))
                query = query.Where(s => s.StudentNumber.Contains(studentNumber));

            if (!string.IsNullOrEmpty(name))
                query = query.Where(s => s.Name.Contains(name));

            if (!string.IsNullOrEmpty(surname))
                query = query.Where(s => s.Surname.Contains(surname));

            return Ok(query.ToList());
        }

    }
}
