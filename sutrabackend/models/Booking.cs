using System;

namespace sutrabackend.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public string? UserName { get; set; }

        public DateTime BookingDate { get; set; }

        public string? Branch { get; set; }

        public string Status { get; set; } = "Pending";

        public string? PartnerSite { get; set; }

        public string? PartnerReference { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}