using System;

namespace sutrabackend.Models
{
    public class ProfileResult
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string Email { get; set; } = string.Empty;

        public decimal Height { get; set; }

        public decimal Weight { get; set; }

        public int Age { get; set; }

        public string? Gender { get; set; }

        public string? Hijab { get; set; }

        public decimal? BMI { get; set; }

        public string? Size { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}