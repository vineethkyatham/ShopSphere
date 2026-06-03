using ShopSphere.Application.DTOs.Products;
using ShopSphere.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();

        Task<ProductDto?> GetByIdAsync(int id);

        Task CreateAsync(CreateProductDto dto);

        Task<bool> UpdateAsync(int id, CreateProductDto dto);

        Task<bool> DeleteAsync(int id);

        Task<List<ProductDto>> GetFilteredProductsAsync(
                          ProductQueryParameters query);

    }
}
