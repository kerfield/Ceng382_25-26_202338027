using System.ComponentModel.DataAnnotations;

namespace CareBite.Models
{
    public class RatingViewModel
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public string MenuItemName { get; set; } = "";

        [Required]
        [Range(1, 5)]
        public int Score { get; set; } = 5;

        [StringLength(500)]
        public string? Comment { get; set; }
    }
}