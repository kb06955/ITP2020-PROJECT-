using E_API.Data;
using E_API.model.Dtos;
using E_API.model.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LecturerController : ControllerBase
    {
        private readonly EducoreContext _context;

        public LecturerController(EducoreContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllLecturers()
        {
            return Ok(_context.Lecturers.ToList());
        }
        [HttpPost]
        public IActionResult AddLecturer([FromBody] LecturerDto dto)
        {
            var lecturer = new Lecturer
            {
                StaffNumber = IdGenerator.GenerateStaffNumber(),
                Name = dto.Name,
                Surname = dto.Surname
            };

            _context.Lecturers.Add(lecturer);
            _context.SaveChanges();

            return Ok(lecturer);
        }
        [HttpGet("search")]
        public IActionResult SearchLecturers(string? staffNumber, string? name, string? surname)
        {
            var query = _context.Lecturers.AsQueryable();

            if (!string.IsNullOrEmpty(staffNumber))
                query = query.Where(l => l.StaffNumber.Contains(staffNumber));

            if (!string.IsNullOrEmpty(name))
                query = query.Where(l => l.Name.Contains(name));

            if (!string.IsNullOrEmpty(surname))
                query = query.Where(l => l.Surname.Contains(surname));

            return Ok(query.ToList());
        }
    }
}
