using System;
using ECommerce.Application.Feature.Products.Queries.GetProduct;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Mapster;

namespace ECommerce.Application.Services;

public class ProductService(IUnitOfWork uow) : IProductService
{
  //Dikkat!! Sahte bir koleksiyon. Bunun db'den geleceğini hayal edin.
  // private List<Product> products = [
  //     new Product{ Id =1, Name="Ürün A", Price=100, Sku="TST-001", CategoryId=1, Stock=20},
  //     new Product{ Id =2, Name="Ürün B", Price=150, Sku="TST-002", CategoryId=2, Stock=200},
  //     new Product{ Id =3, Name="Ürün C", Price=200, Sku="TST-003", CategoryId=3, Stock=10}

  // ];
  public async Task<Product> AddProductAsync(CreateProductRequest productRequest)
  {

    // var product = new Product
    // {
    //   Name = productRequest.Name,
    //   CategoryId = productRequest.CategoryId,
    //   Price = productRequest.Price,
    //   Sku = productRequest.Sku,
    //   Stock = productRequest.Stock

    // };

    var product = productRequest.Adapt<Product>();
    await uow.ProductRepository.AddAsync(product);
    await uow.SaveChangesAsync();
    return product;
  }

  public async Task<Product?> GetProductAsync(int id)
  {
    var product =  await uow.ProductRepository.GetByIdAsync(id);
    if (product is null)
    {
       throw new NotFoundException($"id'si {id} olan bir ürün bulunamadı");
    }
    
    return product;
  }

  public async Task<List<Product>> GetProductsAsync()
  {
    return (await uow.ProductRepository.ListAsync()).ToList();
  }

  public async Task<Product?> UpdateAsync(Product product)
  {
    var existing = await uow.ProductRepository.IsExistAsync(product.Id);
    if (!existing)
    {
      return null;
    }

    // existing.Name = product.Name;
    // existing.CategoryId = product.CategoryId;
    // existing.Price = product.Price;
    // existing.Sku = product.Sku;
    // existing.Stock = product.Stock;
    uow.ProductRepository.Update(product);
    await uow.SaveChangesAsync();
    return product;
  }

  public async Task<bool> DeleteAsync(int id)
  {
    var existing = await uow.ProductRepository.GetByIdAsync(id);
    if (existing is null)
    {
      return false;
    }

    uow.ProductRepository.Remove(existing);
    await uow.SaveChangesAsync();
    return true;
  }

  public async Task<IReadOnlyList<ProductResponseWithCategory>> GetProductsByCategoryAsync(int id)
  {
    var products = await uow.ProductRepository.GetProductsByCategory(id);
    // var response = products.Select(p=> new ProductResponseWithCategory(Id: p.Id,
    //                                         Name:p.Name, Sku: p.Sku, Price:p.Price, Stock: p.Stock,
    //                                         CategoryName:p.Category?.Name ?? ""));

    var response = products.Adapt<IReadOnlyList<ProductResponseWithCategory>>();


    return response;

  }

  public async Task<IReadOnlyList<Product>> SearchAsync(string name)
  {
    return await uow.ProductRepository.SearchAsync(name);
  }

  public async Task<IReadOnlyList<Product>> SearchAsync(decimal min, decimal max)
  {
    return await uow.ProductRepository.SearchAsync(min, max);
  }


}
