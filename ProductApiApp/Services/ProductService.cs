using Microsoft.EntityFrameworkCore;
using ProductApiApp.DTOs;
using ProductApiApp.Entities;
using ProductApiApp.Data;

namespace ProductApiApp.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;

        public ProductService(AppDbContext db) { _db = db; }

        public async Task<IEnumerable<ProductReadDto>> GetAllAsync(string? category, decimal? minPrice, decimal? maxPrice, int? page, int? pageSize, string? sort)
        {
            var q = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(p => p.Category == category);

            if (minPrice.HasValue)
                q = q.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                q = q.Where(p => p.Price <= maxPrice.Value);

            if (!string.IsNullOrWhiteSpace(sort))
            {
                var s = sort.Trim().ToLower();
                q = s switch
                {
                    "name" => q.OrderBy(p => p.Name),
                    "-name" => q.OrderByDescending(p => p.Name),
                    "price" => q.OrderBy(p => p.Price),
                    "-price" => q.OrderByDescending(p => p.Price),
                    _ => q.OrderBy(p => p.Id)
                };
            }
            else
            {
                q = q.OrderBy(p => p.Id);
            }

            if (page.HasValue && pageSize.HasValue && page.Value > 0 && pageSize.Value > 0)
            {
                q = q.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
            }

            var list = await q.AsNoTracking().ToListAsync();
            return list.Select(p => new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<ProductReadDto?> GetByIdAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return null;

            return new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CreatedAt = p.CreatedAt
            };
        }

        public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
        {
            var p = new Product { Name = dto.Name, Category = dto.Category, Price = dto.Price, StockQuantity = dto.StockQuantity };
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return new ProductReadDto { Id = p.Id, Name = p.Name, Category = p.Category, Price = p.Price, StockQuantity = p.StockQuantity, CreatedAt = p.CreatedAt };
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return false;

            p.Name = dto.Name;
            p.Category = dto.Category;
            p.Price = dto.Price;
            p.StockQuantity = dto.StockQuantity;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return false;
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
