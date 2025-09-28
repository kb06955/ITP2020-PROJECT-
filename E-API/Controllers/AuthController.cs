using E_API.model.Dtos;
using E_API.model.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using E_API.model.Dtos;

namespace E_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ✅ Register (Admin can create users with StudentNumber/StaffNumber)
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            // Here we set UserName to StudentNumber or StaffNumber
            var user = new AppUser
            {
                UserName = dto.Identifier, // e.g. STU123 / STF456
                FullName = dto.FullName,
                Email = dto.Email,
                Role = dto.Role
            };

            var result = _userManager.CreateAsync(user, dto.Password).Result;

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            _userManager.AddToRoleAsync(user, dto.Role).Wait();

            return Ok("User registered successfully");
        }

        // ✅ Login using StudentNumber or StaffNumber + Password
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            // find by StudentNumber or StaffNumber
            var user = _userManager.Users.FirstOrDefault(u => u.UserName == dto.Identifier);
            if (user == null) return Unauthorized("User not found");

            var result = _signInManager.PasswordSignInAsync(user.UserName, dto.Password, false, false).Result;
            if (!result.Succeeded) return Unauthorized("Invalid credentials");

            return Ok(new { message = "Login successful", role = user.Role, identifier = user.UserName });
        }

        // ✅ Logout
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().Wait();
            return Ok("Logged out successfully");
        }
    }
}

