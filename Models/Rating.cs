using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CareBite.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }

        public string? CaretakerId { get; set; }

        public IdentityUser? Caretaker { get; set; }

        public int OrderId { get; set; }

        public Order? Order { get; set; }

        public int OrderItemId { get; set; }

        public OrderItem? OrderItem { get; set; }

        public int MenuItemId { get; set; }

        public MenuItem? MenuItem { get; set; }

        [Required]
        [Range(1, 5)]
        public int Score { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}