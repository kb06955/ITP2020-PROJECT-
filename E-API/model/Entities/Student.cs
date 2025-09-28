namespace E_API.model.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentNumber { get; set; }  // auto-generated
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string HomeAddress { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
