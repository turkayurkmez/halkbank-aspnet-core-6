using System;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db)
{
    /*
    Bu fonksiyon, çoklu joinin nasıl yazılacağını göstermek için yazıldı.
    Şu an için hiçbir yerden test edilmiyor / çağırılmıyor
    */
   public Order? GetOrder(int id)
    {
        return db.Orders.AsNoTracking()
                        .Include(o=>o.OrderItems)// join -> OrderItems 
                        .ThenInclude(i=>i.Product)//join -> Products
                        .ThenInclude(p=>p.Category)//join -> Category
                        .FirstOrDefault(o=>o.Id == id);

    }
}
