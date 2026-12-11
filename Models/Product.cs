using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetStoreWeb.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string PetType { get; set; } = "Cat"; // "Cat" 或 "Dog"

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<RestockSubscription> RestockSubscriptions { get; set; } = new List<RestockSubscription>();
    }
}
