using System;

namespace ECommerce.Application.Contracts;

public interface IRepository<T> where T:class, new()
{
   Task<T?> GetByIdAsync(int id);

   Task<IReadOnlyList<T>> ListAsync();

   Task AddAsync(T entity);

   void Update(T entity);
   void Remove(T enitty);

}
