namespace ProductApiApp.DTOs
{
    public class ProductReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Category { get; set; } = default!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public bool InStock => StockQuantity > 0;
    }
}
