using E_API.model.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_API.Data
{
    public class EducoreContext : IdentityDbContext<AppUser>
    {
        public EducoreContext(DbContextOptions<EducoreContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
