using System.ComponentModel.DataAnnotations;

namespace ShopEase.Models
{
    public class CheckoutViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        public List<CartItem>? CartItems { get; set; }
    }
}