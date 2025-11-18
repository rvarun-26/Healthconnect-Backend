using AuthenticationService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")] 
    [ApiController] 
    public class RegisterController : ControllerBase
    {
        private readonly UserDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogger<RegisterController> _logger;

      
        public RegisterController(UserDbContext context, IConfiguration config, ILogger<RegisterController> logger)
        {
            _context = context;
            _config = config;
            _logger = logger;
        }

        // POST: api/Register
        [HttpPost]
        public async Task<IActionResult> Register([FromForm] User user, IFormFile? profileImage)
        {  
            user.Role = user.Role.ToLower();

            var exists = await _context.Register.AnyAsync(u => u.Email == user.Email); // c# linq translates this into sql select statement
            if (exists)
            {
                _logger.LogWarning("Registration failed: Email already registered for {Email}.", user.Email); // LOG
                return Conflict("Email already registered.");
            }
            // Validations for doctor role
            if (user.Role == "doctor")
            {
                if (string.IsNullOrWhiteSpace(user.Specialization))
                {
                    _logger.LogWarning("Registration failed for doctor {Email}: Specialization missing.", user.Email); // LOG
                    return BadRequest("Specialization is required for doctors.");
                }

                if (user.Experience == null || user.Experience < 0)
                {
                    _logger.LogWarning("Registration failed for doctor {Email}: Invalid experience.", user.Email); // LOG
                    return BadRequest("Valid experience is required for doctors.");
                }
                //storing image in root folder and saving path in db
                if (profileImage != null && !string.IsNullOrWhiteSpace(profileImage.FileName))
                {
                    var folderPath = Path.Combine("wwwroot", "images", "doctors");
                    Directory.CreateDirectory(folderPath);

                    var safeFileName = Path.GetFileName(profileImage.FileName);
                    var fileName = $"{Guid.NewGuid()}_{safeFileName}";
                    var filePath = Path.Combine(folderPath, fileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profileImage.CopyToAsync(stream);
                    }

                    user.ProfileImageUrl = $"/images/doctors/{fileName}";
                }
                else
                {
                    _logger.LogWarning("Registration failed for doctor {Email}: Profile image required.", user.Email); // LOG
                    return BadRequest("Profile image is required for doctors.");
                }
            }
            else
            {
           
                user.Specialization = null;
                user.Experience = null;
                user.ProfileImageUrl = null;
            }

            _context.Register.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("New user registered successfully. ID: {Id}, Email: {Email}, Role: {Role}.", // LOG
                user.Id, user.Email, user.Role);

            //GenerateJwtToken is defined below
            var token = GenerateJwtToken(user.Email, user.Role);

            var response = new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                Specialization = user.Role == "doctor" ? user.Specialization : null,
                Experience = user.Role == "doctor" ? user.Experience : null,
                ProfileImageUrl = user.Role == "doctor" ? user.ProfileImageUrl : null,
                Token = token
            };

            return Ok(response);
        }

        // JWT token generation method
        private string GenerateJwtToken(string email, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])); //coverts key to byte array
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);  //byte array to signing cryptographic credentials

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"], //who issues the token
                audience: _config["Jwt:Audience"], //who is the intended recipient
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token); //converts token to base64 string
        }

        // GET: api/Register
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAllRegisteredUsers()
        {
            var users = await _context.Register.ToListAsync();

            var result = users.Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.Role,
                Specialization = u.Role == "doctor" ? u.Specialization : null,
                Experience = u.Role == "doctor" ? u.Experience : null,
                ProfileImageUrl = u.Role == "doctor" ? u.ProfileImageUrl : null
            }).ToList();

            return Ok(result);
        }

        // GET: api/Register/specialization/{name}
        //fetch doctors by specialization
        [HttpGet("specialization/{name}")]
        public async Task<ActionResult<IEnumerable<object>>> GetDoctorsBySpecialization(string name)
        {
            var doctors = await _context.Register
                .Where(u => u.Role == "doctor" &&
                            u.Specialization != null &&
                            u.Specialization.ToLower().Contains(name.ToLower()))
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Specialization,
                    u.Experience,
                    u.ProfileImageUrl,
                  
                })
                .ToListAsync();

            return Ok(doctors);
        }


        // GET: api/Register/5
        //single fetch by id
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetRegisteredUserById(int id)
        {
            var user = await _context.Register.FindAsync(id);
            if (user == null)
                return NotFound();

            var result = new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                Specialization = user.Role == "doctor" ? user.Specialization : null,
                Experience = user.Role == "doctor" ? user.Experience : null,
                ProfileImageUrl = user.Role == "doctor" ? user.ProfileImageUrl : null
            };

            return Ok(result);
        }

        // PUT: api/Register/5
        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateRegisteredUser(int id, [FromForm] User updatedUser, IFormFile? profileImage)
        {
            if (id != updatedUser.Id)
                return BadRequest("User ID mismatch.");

            if (updatedUser.Role == "doctor")
            {
                if (string.IsNullOrWhiteSpace(updatedUser.Specialization))
                    return BadRequest("Specialization is required for doctors.");

                if (updatedUser.Experience == null || updatedUser.Experience < 0)
                    return BadRequest("Valid experience is required for doctors.");

                if (profileImage != null && !string.IsNullOrWhiteSpace(profileImage.FileName))
                {
                    var folderPath = Path.Combine("wwwroot", "images", "doctors");
                    Directory.CreateDirectory(folderPath);

                    var safeFileName = Path.GetFileName(profileImage.FileName);
                    var fileName = $"{Guid.NewGuid()}_{safeFileName}";
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profileImage.CopyToAsync(stream);
                    }

                    updatedUser.ProfileImageUrl = $"/images/doctors/{fileName}";
                }
            }
            else
            {
                updatedUser.Specialization = null;
                updatedUser.Experience = null;
                updatedUser.ProfileImageUrl = null;
            }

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

        // DELETE: api/Register/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegisteredUser(int id)
        {
            var user = await _context.Register.FindAsync(id);
            if (user == null)
            {
                _logger.LogWarning("Deletion attempt failed: User with ID {Id} not found.", id); // LOG
                return NotFound("User not found.");
            }

            var deletedEmail = user.Email;
            _context.Register.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User account deleted successfully. ID: {Id}, Email: {Email}.", id, deletedEmail); // LOG

            return NoContent();
        }
    }
}