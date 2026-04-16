using System;

namespace sutrabackend.Models
{
    public class User
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? Password { get; set; }

        public string? LoginProvider { get; set; }

        public string? Gender { get; set; }

        public string? Hijab { get; set; }

        public int? Age { get; set; }

        public decimal? Height { get; set; }

        public decimal? Weight { get; set; }

        public bool IsAdmin { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}