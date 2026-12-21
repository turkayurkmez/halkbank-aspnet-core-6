using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Contracts;

public interface IUnitOfWork
{
    IProductRepository ProductRepository {get;}
    IRepository<Category> CategoryRepository { get; }
    IRepository<Customer> CustomerRepository {get;}
    Task<int> SaveChangesAsync();
}

