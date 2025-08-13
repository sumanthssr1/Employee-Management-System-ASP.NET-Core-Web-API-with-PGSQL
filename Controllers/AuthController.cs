using EmployeeManagementwithPGS.AuthenticationService;
using EmployeeManagementwithPGS.DBContext;
using EmployeeManagementwithPGS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagementwithPGS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly PgDBContext _Context;

        public AuthController(IAuthenticationService authService, PgDBContext context)
        {
            _authService = authService;
            _Context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                throw new Exception("UserName and Password should needed.... Please enter Username and password!!!...");
            }

            var user = _Context.Users.FirstOrDefault(x => x.Email == model.Username);
            if (user == null)
            {
                return Unauthorized("Invalid UserName and Password... Please try again");
            }

            var result = await _authService.Authenticate(model.Username, model.Password);
            if (!result)
            {
                return Unauthorized("Invalid password.");
            }
            var token = _authService.GenerateJwtToken(user);

            return Ok(token);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Users user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if email already exists
            var existingUser = _Context.Users.FirstOrDefault(u => u.Email == user.Email);
            if (existingUser != null)
                return Conflict("Email is already registered.");

            // Hash the password
            user.Password = GetSha256Hash(user.Password);

            // Set default status if needed
            if (!Enum.IsDefined(typeof(Status), user.Status))
                user.Status = Status.Active;

            // Add and save
            _Context.Users.Add(user);
            await _Context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully", userId = user.Id });
        }

        // SHA256 hash method
        private string GetSha256Hash(string input)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
        public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    // here are the sample user_email and password details to enter to get JWT code
    /*       As the password has been hashed and stored in Database.
     *       {
   "username": "Sam@gmail.com",
   "password": "P_Suman@2025"
 }


 Student example object
             {
   "username": "Suman@gmail.com",
   "password": "Sumanth@12345"
 }
      "email": "Raj@example.com",
  "password": "Raj1234",
 */

}
