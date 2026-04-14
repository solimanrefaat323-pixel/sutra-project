using Microsoft.AspNetCore.Mvc;
using sutrabackend.Data;
using sutrabackend.Models;

namespace sutrabackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] Booking booking)
        {
            try
            {
                if (booking == null)
                    return BadRequest(new { error = "بيانات الحجز غير موجودة" });

                if (string.IsNullOrWhiteSpace(booking.UserEmail))
                    return BadRequest(new { error = "البريد الإلكتروني مطلوب" });

                if (booking.BookingDate == default)
                    return BadRequest(new { error = "تاريخ الحجز مطلوب" });

                if (string.IsNullOrWhiteSpace(booking.Branch))
                    return BadRequest(new { error = "الفرع مطلوب" });

                booking.CreatedAt = DateTime.UtcNow;

                if (string.IsNullOrWhiteSpace(booking.Status))
                    booking.Status = "Pending";

                if (string.IsNullOrWhiteSpace(booking.PartnerSite))
                    booking.PartnerSite = "Partner Demo Site";

                booking.PartnerReference = $"REF-{DateTime.UtcNow:yyyyMMddHHmmss}";

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "تم الحجز بنجاح",
                    bookingId = booking.Id,
                    partnerReference = booking.PartnerReference
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}