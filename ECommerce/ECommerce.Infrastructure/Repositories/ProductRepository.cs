using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Migrations;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext context) : Repository<Product>(context), IProductRepository
{
 
    public async Task<IReadOnlyList<Product>> GetProductsByCategory(int id)
    {

        //Eager Loading: Geliştirici istediğinde (Include ile) JOIN ilişkisi kuran pattern.
        //Lazy Loading: Geliştirici istemese bile tüm navigation property'ler için JOIN ile sorgu çeker. Bu n + 1 sorununa sebep olacağından
        //istenmeyen bir durumdur
        return await context.Products.AsNoTracking()
                                     .Include(p => p.Category)
                                     .Where(p => p.CategoryId == id)
                                     .ToListAsync();
    }

 
 
    public async Task<IReadOnlyList<Product>> SearchAsync(string name)
    {
        return await ListAsync(p=>p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(decimal min, decimal max)
    {
        return await ListAsync(p=>p.Price >= min && p.Price <= max);
        
    }

 
}
