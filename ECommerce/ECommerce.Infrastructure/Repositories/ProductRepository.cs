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

    public async Task<Product?> GetByIdAsync(int id)
    {
        //Eager Loading: Geliştirici istediğinde (Include ile) JOIN ilişkisi kuran pattern.
        //Lazy Loading: Geliştirici istemese bile tüm navigation property'ler için JOIN ile sorgu çeker. Bu n + 1 sorununa sebep olacağından
        //istenmeyen bir durumdur
        return await context.Products.AsNoTracking().Include(p=>p.Category).FirstOrDefaultAsync(p => p.Id == id);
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
