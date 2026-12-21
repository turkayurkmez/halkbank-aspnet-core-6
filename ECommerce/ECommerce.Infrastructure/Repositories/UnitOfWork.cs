using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{

    private IProductRepository productRepository;

    private IRepository<Category> categoryRepository;

    private IRepository<Customer> customerRepository;

    public IProductRepository ProductRepository => productRepository ??= new ProductRepository(db);

    public IRepository<Category> CategoryRepository => categoryRepository ??= new Repository<Category>(db);

    public IRepository<Customer> CustomerRepository => customerRepository ??= new Repository<Customer>(db);

    public async Task<int> SaveChangesAsync()
    {
         try
         {
            return await db.SaveChangesAsync();
         }
         catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
         {
            
            throw new DbUpdateException(ex.Message,ex.InnerException);
         }
    }
}
