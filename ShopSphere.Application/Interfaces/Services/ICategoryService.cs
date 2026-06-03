

using ShopSphere.Application.DTOs.Categories;

namespace ShopSphere.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();

        Task CreateAsync (CreateCategoryDto dto);
    }
}
