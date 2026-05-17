using System.ComponentModel.DataAnnotations;

namespace CareBite.Models
{
    public class EmailLog
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string RecipientEmail { get; set; } = "";

        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = "";

        [Required]
        public string Body { get; set; } = "";

        public string EmailType { get; set; } = "";

        public bool IsSent { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}