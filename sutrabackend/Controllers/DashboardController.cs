using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using sutrabackend.Data;

namespace sutrabackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            try
            {
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

                if (string.IsNullOrWhiteSpace(userEmail))
                    return Unauthorized(new { error = "المستخدم غير مسجل دخول" });

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

                if (user == null)
                    return Unauthorized(new { error = "المستخدم غير موجود في قاعدة البيانات" });

                if (!user.IsAdmin)
                    return StatusCode(403, new { error = "غير مسموح لك بالدخول إلى الـ Dashboard" });

                var usersCount = await _context.Users.CountAsync();
                var profilesCount = await _context.ProfileResults.CountAsync();
                var bookingsCount = await _context.Bookings.CountAsync();

                var latestUsers = await _context.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(5)
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        u.LoginProvider,
                        u.IsAdmin,
                        u.CreatedAt
                    })
                    .ToListAsync();

                var latestBookings = await _context.Bookings
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(5)
                    .Select(b => new
                    {
                        b.Id,
                        b.UserName,
                        b.UserEmail,
                        b.BookingDate,
                        b.Branch,
                        b.Status,
                        b.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    usersCount,
                    profilesCount,
                    bookingsCount,
                    latestUsers,
                    latestBookings
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}