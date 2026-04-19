namespace SuperMarketInventory.Models
{
    public class StockDraft
    {

        public int Id { get; set; }

        public string Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; } = null!;
        public DateTime Expiry { get; set; } 
        public string Factory { get; set; } = null!;
        public string? Status { get; set; } = null!;
        public string? Handler { get; set; } = null!;

    }
}
