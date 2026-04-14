using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sutrabackend.Data;
using sutrabackend.Models;
using System;

namespace sutrabackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] ProfileResult input)
        {
            try
            {
                if (input == null)
                    return BadRequest(new { error = "البيانات غير موجودة" });

                if (string.IsNullOrWhiteSpace(input.Email))
                    return BadRequest(new { error = "البريد الإلكتروني مطلوب" });

                if (input.Height <= 0)
                    return BadRequest(new { error = "الطول لازم يكون أكبر من صفر" });

                if (input.Weight <= 0)
                    return BadRequest(new { error = "الوزن لازم يكون أكبر من صفر" });

                if (input.Age <= 0)
                    return BadRequest(new { error = "العمر لازم يكون أكبر من صفر" });

                if (string.IsNullOrWhiteSpace(input.Gender))
                    return BadRequest(new { error = "النوع مطلوب" });

                decimal heightInM = input.Height / 100m;
                input.BMI = input.Weight / (heightInM * heightInM);

                if (input.BMI < 18.5m)
                    input.Size = "S";
                else if (input.BMI < 25m)
                    input.Size = "M";
                else if (input.BMI < 30m)
                    input.Size = "L";
                else
                    input.Size = "XL";

                input.CreatedAt = DateTime.UtcNow;

                string gender = input.Gender.Trim().ToLower();
                string aiSuggestion = "";

                if (gender == "female")
                {
                    if (input.Hijab == "yes")
                    {
                        aiSuggestion = input.Age < 25
                            ? "ستايل شبابي محجب: فستان واسع + حجاب كاجوال"
                            : "ستايل أنيق محجب: عباية شيك + حجاب كلاسيك";
                    }
                    else
                    {
                        aiSuggestion = input.Age < 25
                            ? "ستايل عصري: فستان كاجوال أو لوك شبابي"
                            : "ستايل راقي: فستان أنيق أو بدلة كلاسيك";
                    }
                }
                else
                {
                    aiSuggestion = input.Age < 25
                        ? "ستايل شبابي: تيشيرت + جاكيت كاجوال"
                        : "ستايل رسمي: قميص + بدلة أنيقة";
                }

                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == input.Email);

                if (existingUser == null)
                {
                    existingUser = new User
                    {
                        Name = input.Name,
                        Email = input.Email,
                        Gender = input.Gender,
                        Hijab = input.Hijab,
                        Age = input.Age,
                        Height = input.Height,
                        Weight = input.Weight,
                        LoginProvider = "Website",
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Users.Add(existingUser);
                }
                else
                {
                    existingUser.Name = input.Name;
                    existingUser.Gender = input.Gender;
                    existingUser.Hijab = input.Hijab;
                    existingUser.Age = input.Age;
                    existingUser.Height = input.Height;
                    existingUser.Weight = input.Weight;
                }

                var profileHistory = new ProfileResult
                {
                    Name = input.Name,
                    Email = input.Email,
                    Height = input.Height,
                    Weight = input.Weight,
                    Age = input.Age,
                    Gender = input.Gender,
                    Hijab = input.Hijab,
                    BMI = input.BMI,
                    Size = input.Size,
                    CreatedAt = DateTime.UtcNow
                };

                _context.ProfileResults.Add(profileHistory);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    bmi = Math.Round(input.BMI.Value, 2),
                    size = input.Size,
                    aiStyleSuggestion = aiSuggestion,
                    message = "تم حساب المقاس والستايل وحفظ البيانات بنجاح"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("user-details")]
        public async Task<IActionResult> GetUserDetails([FromQuery] string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return BadRequest(new { error = "البريد الإلكتروني مطلوب" });

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                    return NotFound(new { error = "المستخدم غير موجود" });

                var latestProfile = await _context.ProfileResults
                    .Where(p => p.Email == email)
                    .OrderByDescending(p => p.CreatedAt)
                    .FirstOrDefaultAsync();

                return Ok(new
                {
                    name = user.Name,
                    email = user.Email,
                    loginProvider = user.LoginProvider,
                    isAdmin = user.IsAdmin,
                    gender = user.Gender,
                    hijab = user.Hijab,
                    age = user.Age,
                    height = user.Height,
                    weight = user.Weight,
                    latestBmi = latestProfile != null ? latestProfile.BMI : null,
                    latestSize = latestProfile != null ? latestProfile.Size : null,
                    createdAt = user.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}