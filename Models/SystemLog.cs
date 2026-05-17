using System.ComponentModel.DataAnnotations;

namespace CareBite.Models
{
    public class SystemLog
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public string? UserEmail { get; set; }

        public string? UserRole { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; } = "";

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = "";

        public string? IpAddress { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}