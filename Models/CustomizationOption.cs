using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBite.Models
{
    public class CustomizationOption
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraPrice { get; set; }

        public bool IsRemovable { get; set; }

        public int CustomizationGroupId { get; set; }

        public CustomizationGroup? CustomizationGroup { get; set; }
    }
}