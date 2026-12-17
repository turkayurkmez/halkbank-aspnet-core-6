using System;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext appDbContext)
    {
         await appDbContext.Database.MigrateAsync();
         if (!await appDbContext.Categories.AnyAsync())
         {
            var electronics = new Category{ Name ="Elektronik"};
            var clothing = new Category{ Name ="Giyim"};
            var books = new Category { Name ="Kitap"};

            appDbContext.Categories.AddRange(electronics, clothing, books);
            //Persistence API: DbSet<> koleksiyonlarını ve Category gibi entity'lerdeki değişiklikleri izle. Güncelleme, silme ya da 
            //ekleme yapıldığını tespit et ve bu değişiklikleri db'ye kaydet:
            await appDbContext.SaveChangesAsync();

            appDbContext.Products.AddRange(
                new Product{ Name = "Bluetooth klavye", CategoryId=electronics.Id, Price=1500, Sku="ELK-001", Stock=10},
                new Product{ Name = "Sweatshirt", CategoryId=clothing.Id, Price=750, Sku="GYM-001", Stock=10},
                new Product{ Name = "1Q84", CategoryId=books.Id, Price=1000, Sku="KTP-001", Stock=10}             
            );
         }
         if (!await appDbContext.Customers.AnyAsync())
         {
            appDbContext.Customers.AddRange(
                new Customer{ FullName = "Ebru Çelik", Email="ebru@sample.com" },
                new Customer{ FullName = "Yakup Demiröz", Email="yakup@sample.com" },
                new Customer{ FullName = "Necati Durmaz", Email="necati@sample.com" }
            );
         }
         await appDbContext.SaveChangesAsync();

    }
}
