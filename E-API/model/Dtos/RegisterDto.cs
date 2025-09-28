namespace E_API.model.Dtos
{
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }    // optional
        public string Identifier { get; set; }  // StudentNumber or StaffNumber
        public string Password { get; set; }
        public string Role { get; set; }  // Admin, Lecturer, Student
    }
}
