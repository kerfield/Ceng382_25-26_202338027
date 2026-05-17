using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBite.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Completed";

        public string PaymentStatus { get; set; } = "Successful";

        public string? PaymentLastFourDigits { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}