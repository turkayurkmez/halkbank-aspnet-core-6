using System;
using System.Linq.Expressions;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Contracts;

public interface IRepository<T> where T:class, IEntity, new()
{
   Task<T?> GetByIdAsync(int id);

   Task<IReadOnlyList<T>> ListAsync(Expression<Func<T,bool>> predicate = null);

   Task AddAsync(T entity);

   void Update(T entity);
   void Remove(T enitty);

   Task<bool> IsExistAsync(int id);

}
