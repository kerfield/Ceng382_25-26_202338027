namespace CareBite.Models
{
    public class MenuLocationViewModel
    {
        public List<MenuItemDistanceViewModel> MenuItems { get; set; } = new List<MenuItemDistanceViewModel>();

        public double? UserLatitude { get; set; }

        public double? UserLongitude { get; set; }

        public double? MaxDistanceKm { get; set; }
    }

    public class MenuItemDistanceViewModel
    {
        public MenuItem MenuItem { get; set; } = new MenuItem();

        public double? DistanceKm { get; set; }
    }
}