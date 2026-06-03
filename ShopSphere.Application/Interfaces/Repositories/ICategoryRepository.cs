

using ShopSphere.Domain.Entities;

namespace ShopSphere.Application.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);
        
        Task AddAsync (Category category);

        Task SaveChangesAsync();
    }
}
