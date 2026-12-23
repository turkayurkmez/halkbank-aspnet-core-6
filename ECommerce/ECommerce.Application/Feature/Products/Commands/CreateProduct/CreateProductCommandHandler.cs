using System;
using ECommerce.Application.Requests;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Mapster;
using MediatR;

namespace ECommerce.Application.Feature.Products.Commands.CreateProduct;

/*
  Yeni paradigma: her feature = yeni handler sınıfı....
  Onlarca yıl sonra onlarca/yüzlerce sınıf....
*/
public class CreateProductCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateProductRequest, CreateProductResponse>
{
    public async Task<CreateProductResponse> Handle(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = request.Adapt<Product>();
        await uow.ProductRepository.AddAsync(product);
        await uow.SaveChangesAsync();
        var response = product.Adapt<CreateProductResponse>();
        response.CreatedDate = DateTime.Now;

        return response;

    }

    public async Task<Product> HandleAsync(CreateProductRequest request)
    {
        var product = request.Adapt<Product>();
        await uow.ProductRepository.AddAsync(product);
        await uow.SaveChangesAsync();

        return product;


    }
}
