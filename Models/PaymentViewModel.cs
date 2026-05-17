using System.ComponentModel.DataAnnotations;

namespace CareBite.Models
{
    public class PaymentViewModel
    {
        [Required]
        [Display(Name = "Card Holder Name")]
        public string CardHolderName { get; set; } = "";

        [Required]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; } = "";

        [Required]
        [Display(Name = "Expiration Date")]
        public string ExpirationDate { get; set; } = "";

        [Required]
        [Display(Name = "CVV")]
        public string Cvv { get; set; } = "";

        public CartViewModel Cart { get; set; } = new CartViewModel();
    }
}