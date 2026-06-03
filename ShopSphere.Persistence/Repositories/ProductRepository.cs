using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs.Products;
using ShopSphere.Application.Interfaces.Repositories;
using ShopSphere.Domain.Entities;
using ShopSphere.Persistence.Contexts;

namespace ShopSphere.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context) 
        { 
            _context = context;
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task DeleteAsync(Product product)
        {
             _context.Products.Remove(product);

            await Task.CompletedTask;  
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Id == id); ;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);

            await Task.CompletedTask;
        }

        public async Task<List<Product>> GetFilteredProductsAsync(ProductQueryParameters query)
        {
            IQueryable<Product> products = _context.Products
                .Include(p => p.Category);

            //Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                products = products.Where(p => p.Name.Contains(query.Search));
            }

            //Category Filter
            if (query.CategoryId.HasValue)
            {
                products = products.Where(p =>
                    p.CategoryId == query.CategoryId.Value);
            }

            //Min Price
            if (query.MinPrice.HasValue)
            {
                products = products.Where(p =>
                   p.Price <= query.MinPrice.Value);
            }

            //Max price
            if (query.MaxPrice.HasValue)
            {
                products = products.Where(p =>
                     p.Price <= query.MaxPrice.Value);
            }

            //Sorting 
            products = query.SortBy?.ToLower() switch
            {
                "price" => products.OrderBy(p => p.Price),
                "name" => products.OrderBy(p => p.Name),
                _ => products.OrderBy(p => p.Id)
            };

            //Pagination 
            products = products.Skip(
                (query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize);

            return await products.ToListAsync();    


        }

    }

}
