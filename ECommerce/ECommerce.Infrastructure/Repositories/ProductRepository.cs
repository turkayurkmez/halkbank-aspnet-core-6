using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task AddAsync(Product entity)
    {
       await context.Products.AddAsync(entity);
       await context.SaveChangesAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> GetProductsByCategory(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Product>> ListAsync()
    {
       
        return await context.Products.AsNoTracking().ToListAsync();
    }

    public void Remove(Product enitty)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> SearchAsync(string name)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> SearchAsync(decimal min, decimal max)
    {
        throw new NotImplementedException();
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
