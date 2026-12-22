using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<Product> AddProductAsync(CreateProductRequest product);
    Task<Product?> GetProductAsync(int id);
    Task<List<Product>> GetProductsAsync();
    Task<Product?> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);

    Task<IReadOnlyList<ProductResponseWithCategory>> GetProductsByCategoryAsync(int id);
    Task<IReadOnlyList<Product>> SearchAsync(string name);
    Task<IReadOnlyList<Product>> SearchAsync(decimal min, decimal max);


}
