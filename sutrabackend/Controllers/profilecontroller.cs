using Microsoft.AspNetCore.Mvc;
using sutrabackend.Models;
using System;
using System.Threading.Tasks;

namespace sutrabackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] ProfileResult input)
        {
            try
            {
                // حساب الـ BMI
                double heightInM = input.Height / 100.0;
                input.BMI = (decimal)(input.Weight / (heightInM * heightInM));

                // تحديد المقاس
                if (input.BMI < 18.5m)
                    input.Size = "S";
                else if (input.BMI < 25m)
                    input.Size = "M";
                else if (input.BMI < 30m)
                    input.Size = "L";
                else
                    input.Size = "XL";

                input.CreatedAt = DateTime.UtcNow;

                // اقتراح AI بسيط (مؤقت - صاحبك هيعدله بعدين)
                string aiSuggestion = input.Gender?.ToLower() == "female"
                    ? "اقتراح ستايل: فستان أنيق أسود أو بدلة كلاسيكية"
                    : "اقتراح ستايل: بدلة رسمية أو جاكيت جلد";

                // الرد النهائي
                return Ok(new
                {
                    bmi = input.BMI,
                    size = input.Size,
                    aiStyleSuggestion = aiSuggestion,
                    message = "تم حساب المقاس والستايل بنجاح"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}