using System;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{


    /*
      1. DB nerede?
      2. DB'de hangi tablolar var ve ilişkileri nasıl?
    */

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Customer> Customers => Set<Customer>();

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     //GÜVENLİK AÇIĞI! Bağlantı cümlesi asla kodda olmamalı
    //     optionsBuilder.UseSqlite("sample connection string");
    //     base.OnConfiguring(optionsBuilder);
    // }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Soru 1: Bir tablonun kolonlarında nasıl kurallar olacak (Not null, nvarchar(200) vs.)? 
        //     Eğer Entity'lerde Data Annotations ([Required] vs) varsa EF bunları DB'ye uygular. Ancak unutmayın onların amacı gerçekte Db değil
        //     validasyondur.

        modelBuilder.Entity<Product>().Property(p => p.Sku)
                                      .IsRequired()
                                      .HasMaxLength(50);

        modelBuilder.Entity<Product>().Property(p => p.Price)
                                      .HasColumnType("decimal(8,2)");
                                              

        modelBuilder.Entity<Category>().Property(c => c.Name)
                                       .IsRequired()
                                       .HasMaxLength(100);


        //Soru 2: İki tablo ilişkiliyse bu ilişki nasıl tanımlanır:
        //1. Burada ilişkiyi yazarsınız:
        modelBuilder.Entity<Order>().HasMany(o=>o.OrderItems)
                                    .WithOne()
                                    .HasForeignKey(oi=>oi.OrderId)
                                    .OnDelete(DeleteBehavior.Cascade);  

        //Fluent API:
        // modelBuilder.Entity<OrderItem>().HasOne<Product>()
        //                                 .WithMany()
        //                                 .HasForeignKey(i=>i.ProductId)
        //                                 .OnDelete(DeleteBehavior.Restrict);
        //2. Nesneler arasındaki navigation property'ler sayesinde bu ilişkiler kurulabilir.
        


        base.OnModelCreating(modelBuilder);

    
    }
}
