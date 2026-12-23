using System;
using ECommerce.Application.Requests;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Mapster;

namespace ECommerce.Application.Feature.Products.Commands.CreateProduct;

/*
  Yeni paradigma: her feature = yeni handler sınıfı....
  Onlarca yıl sonra onlarca/yüzlerce sınıf....
*/
public class CreateProductCommandHandler(IUnitOfWork uow)
{
   public async Task<Product> HandleAsync(CreateProductRequest request)
    {
        var product = request.Adapt<Product>();
        await uow.ProductRepository.AddAsync(product);
        await uow.SaveChangesAsync(); 

        return product;       


    }
}
