using System.ComponentModel.DataAnnotations;

namespace CareBite.Models
{
    public class CustomizationGroup
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        public int MenuItemId { get; set; }

        public MenuItem? MenuItem { get; set; }

        public ICollection<CustomizationOption> CustomizationOptions { get; set; } = new List<CustomizationOption>();
    }
}