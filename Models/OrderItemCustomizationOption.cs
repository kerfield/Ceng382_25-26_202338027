using System.ComponentModel.DataAnnotations.Schema;

namespace CareBite.Models
{
    public class OrderItemCustomizationOption
    {
        public int Id { get; set; }

        public int OrderItemId { get; set; }

        public OrderItem? OrderItem { get; set; }

        public int CustomizationOptionId { get; set; }

        public string OptionName { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraPrice { get; set; }
    }
}