using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Contracts;

public interface IProductRepository : IRepository<Product>
{
   Task<IReadOnlyList<Product>> SearchAsync(string name);
   Task<IReadOnlyList<Product>> SearchAsync(decimal min, decimal max);
   Task<IReadOnlyList<Product>> GetProductsByCategory(int id);




}
