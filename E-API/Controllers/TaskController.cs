using E_API.Data;
using E_API.model.Dtos;
using E_API.model.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly EducoreContext _context;

        public TaskController(EducoreContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskDto dto)
        {
            var task = new TaskItem
            {
                TaskId = IdGenerator.GenerateTaskId(),
                TaskName = dto.TaskName,
                DueDate = dto.DueDate,
                ModuleId = dto.ModuleId
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            return Ok(task);
        }

        [HttpGet]
        public IActionResult GetTasks()
        {
            return Ok(_context.Tasks.ToList());
        }
    }
}
