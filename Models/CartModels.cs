namespace CareBite.Models
{
    public class CartItemSession
    {
        public int MenuItemId { get; set; }

        public List<int> SelectedOptionIds { get; set; } = new List<int>();

        public int Quantity { get; set; } = 1;
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();

        public decimal GrandTotal { get; set; }
    }

    public class CartItemViewModel
    {
        public int MenuItemId { get; set; }

        public string MenuItemName { get; set; } = "";

        public string? ImagePath { get; set; }

        public decimal BasePrice { get; set; }

        public List<CustomizationOption> SelectedOptions { get; set; } = new List<CustomizationOption>();

        public int Quantity { get; set; }

        public decimal ItemTotal { get; set; }
    }
}