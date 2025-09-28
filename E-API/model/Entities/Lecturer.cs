namespace E_API.model.Entities
{
    public class Lecturer
    {
        public int Id { get; set; }
        public string StaffNumber { get; set; }  // auto-generated
        public string Name { get; set; }
        public string Surname { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
