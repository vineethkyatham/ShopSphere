using ShopSphere.Application.DTOs.Products;
using ShopSphere.Application.Interfaces.Repositories;
using ShopSphere.Application.Interfaces.Services;
using ShopSphere.Domain.Entities;

namespace ShopSphere.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }
        public async Task CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };
            await _repo.AddAsync(product);
            await _repo.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null)
                return false;

            await _repo.DeleteAsync(product);
            await _repo.SaveChangesAsync();

            return true;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId
            }).ToList();       
            
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);

            if(product == null)
            {
                return null;
            }
            return new ProductDto()
            {
                Id = product.Id,
                Name = product.Name,    
                Description = product.Description,
                Price = product.Price,  
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId
            };
        }

        public async Task<bool> UpdateAsync(int id, CreateProductDto dto)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null)
                return false;
            
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            await _repo.UpdateAsync(product);
            await _repo.SaveChangesAsync();
            return true;
        }
        public async Task<List<ProductDto>> GetFilteredProductsAsync(ProductQueryParameters query)
        {
            var products = await _repo.GetFilteredProductsAsync(query);

            return products.Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name
            }).ToList();     
        }
    }
}
