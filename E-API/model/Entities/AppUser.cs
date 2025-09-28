using Microsoft.AspNetCore.Identity;

namespace E_API.model.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}
