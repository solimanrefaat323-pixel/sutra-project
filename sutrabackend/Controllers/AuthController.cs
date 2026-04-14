using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using sutrabackend.Data;
using sutrabackend.Models;

namespace sutrabackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string MainAdminEmail = "solimanrefaat323@gmail.com";
        private const string JwtKey = "SUPER_SECRET_KEY_12345678901234567890";

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("login-google")]
        public IActionResult LoginWithGoogle()
        {
            var redirectUrl = Url.Action("GoogleResponse", "Auth");
            var properties = new AuthenticationProperties
            {
                RedirectUri = redirectUrl
            };

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-response")]
        public async Task<IActionResult> GoogleResponse()
        {
            var name = User.FindFirst(ClaimTypes.Name)?.Value ?? "Google User";
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "";

            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email not found from Google.");

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            var isAdmin = string.Equals(email, MainAdminEmail, StringComparison.OrdinalIgnoreCase);

            if (existingUser == null)
            {
                existingUser = new User
                {
                    Name = name,
                    Email = email,
                    LoginProvider = "Google",
                    IsAdmin = isAdmin,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(existingUser);
            }
            else
            {
                existingUser.Name = name;
                existingUser.LoginProvider = "Google";
                existingUser.IsAdmin = isAdmin;
            }

            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Email, email),
                new Claim("isAdmin", existingUser.IsAdmin.ToString().ToLower())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            var frontendUrl =
                $"http://127.0.0.1:5500/home.html" +
                $"?name={Uri.EscapeDataString(name)}" +
                $"&email={Uri.EscapeDataString(email)}" +
                $"&provider=Google" +
                $"&token={Uri.EscapeDataString(jwtToken)}" +
                $"&isAdmin={existingUser.IsAdmin.ToString().ToLower()}";

            return Redirect(frontendUrl);
        }
    }
}