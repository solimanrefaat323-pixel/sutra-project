using System.ComponentModel.DataAnnotations;

namespace sutrabackend.Models
{
    public class ProfileResult
    {
        public int Id { get; set; }

        public int UserId { get; set; }   // ربط بالمستخدم

        [Required]
        public string Gender { get; set; } = string.Empty;

        public int Height { get; set; }
        public int Weight { get; set; }
        public int Age { get; set; }

        public decimal BMI { get; set; }

        [Required]
        public string Size { get; set; } = string.Empty;

        public string? AIStyleSuggestion { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}