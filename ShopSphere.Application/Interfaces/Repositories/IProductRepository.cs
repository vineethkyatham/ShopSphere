using ShopSphere.Application.DTOs.Products;
using ShopSphere.Domain.Entities;

namespace ShopSphere.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync (int id);

        Task AddAsync (Product product);

        Task UpdateAsync (Product product);

        Task DeleteAsync (Product product);

        Task<List<Product>> GetFilteredProductsAsync(
            ProductQueryParameters query);
       
        Task SaveChangesAsync();
    }
}
