using AuthenticationService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging; 

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class LoginsController : ControllerBase
    {
        private readonly UserDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogger<LoginsController> _logger; 

        
        public LoginsController(UserDbContext context, IConfiguration config, ILogger<LoginsController> logger)
        {
            _context = context;
            _config = config;
            _logger = logger; 
        }

        // POST: api/Logins/authenticate
        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                _logger.LogError("Authentication failed: Missing credentials in request."); // LOG
                return BadRequest("Email and password are required.");
            }

            if (request.Role != "doctor")
                request.Specialization = null;

            var user = await _context.Register.FirstOrDefaultAsync(u =>
                u.Email == request.Email &&
                u.Password == request.Password &&
                u.Role == request.Role &&
                (request.Role != "doctor" || u.Specialization == request.Specialization));

            if (user == null)
            {
                _logger.LogWarning("Login Failed: Invalid credentials or specialization mismatch for email: {Email}", request.Email); // LOG
                return Unauthorized("Invalid credentials or specialization mismatch.");
            }

            var normalizedRole = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(user.Role.ToLower());
        
            var token = GenerateJwtToken(user.Email, normalizedRole);

            _logger.LogInformation("Login Successful. User: {Name}, Email: {Email}, Role: {Role}", user.Name, user.Email, user.Role); // LOG

            var response = new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                Specialization = user.Role == "doctor" ? user.Specialization : null,
                Token = token
            };

            return Ok(response);
        }

        // HELPER METHOD
        private string GenerateJwtToken(string email, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));  
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // GET: api/Logins
        //get all info from Register table 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAllLogins()
        {
            var users = await _context.Register.ToListAsync();

            var result = users.Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.Role,
                Specialization = u.Role == "doctor" ? u.Specialization : null
            }).ToList();

            return Ok(result);
        }

        // GET: api/Logins/email/{email}
        [HttpGet("email/{email}")]
        public async Task<ActionResult<object>> GetUserByEmail(string email)
        {
            var user = await _context.Register.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound();

            var result = new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                Specialization = user.Role == "doctor" ? user.Specialization : null
            };

            return Ok(result);
        }

        // PUT: api/Logins/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRegisteredUser(int id, User updatedUser)
        {
            if (id != updatedUser.Id)
                return BadRequest("User ID mismatch.");

            if (updatedUser.Role == "doctor" && string.IsNullOrWhiteSpace(updatedUser.Specialization))
                return BadRequest("Specialization is required for doctors.");

            if (updatedUser.Role != "doctor")
                updatedUser.Specialization = null;

            _context.Entry(updatedUser).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Register.Any(u => u.Id == id))
                    return NotFound("User not found.");
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Logins/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegisteredUser(int id)
        {
            var user = await _context.Register.FindAsync(id);
            if (user == null)
                return NotFound("User not found.");

            _logger.LogInformation("Account deletion executed. ID: {Id}, Email: {Email}.", id, user.Email); // LOG

            _context.Register.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}