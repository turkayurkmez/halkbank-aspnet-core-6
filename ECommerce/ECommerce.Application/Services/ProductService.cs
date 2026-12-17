using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    //Dikkat!! Sahte bir koleksiyon. Bunun db'den geleceğini hayal edin.
    // private List<Product> products = [
    //     new Product{ Id =1, Name="Ürün A", Price=100, Sku="TST-001", CategoryId=1, Stock=20},
    //     new Product{ Id =2, Name="Ürün B", Price=150, Sku="TST-002", CategoryId=2, Stock=200},
    //     new Product{ Id =3, Name="Ürün C", Price=200, Sku="TST-003", CategoryId=3, Stock=10}

    // ];
    public async Task<Product> AddProductAsync(Product product)
    {
        await productRepository.AddAsync(product);
        return product;
    }

    public async Task<Product?> GetProductAsync(int id)
    {
      return await productRepository.GetByIdAsync(id);
    }

    public async Task<List<Product>> GetProductsAsync()
    {
      return (await productRepository.ListAsync()).ToList();
    }
}
