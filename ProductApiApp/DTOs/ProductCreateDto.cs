using System.ComponentModel.DataAnnotations;

namespace ProductApiApp.DTOs
{
    public class ProductCreateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = default!;


        [Required, MaxLength(100)]
        public string Category { get; set; } = default!;


        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }


        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0;
    }
}
