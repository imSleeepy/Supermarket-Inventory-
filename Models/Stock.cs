using System.ComponentModel.DataAnnotations;

namespace SuperMarketInventory.Models
{
    public class Stock
    {
        public int Id { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
        [Required]
        public string Product { get; set; } = null!;
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be at higher than 0")]
        public decimal Price { get; set; }
        [Required]
        public string Category { get; set; } = null!;
        [Required]
        public DateTime Expiry { get; set; }
        public string? Status { get; set; } = null!;
        [Required]
        public string Factory { get; set; } = null!;
        public string? Handler { get; set; } = null!;

    }
}
