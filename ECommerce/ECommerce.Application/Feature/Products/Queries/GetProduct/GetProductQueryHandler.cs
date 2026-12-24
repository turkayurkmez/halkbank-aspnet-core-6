using System;
using ECommerce.Domain.Contracts;
using Mapster;
using MediatR;

namespace ECommerce.Application.Feature.Products.Queries.GetProduct;

public class GetProductQueryHandler(IUnitOfWork uow) : IRequestHandler<GetProductByIdRequest, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdRequest request, CancellationToken cancellationToken)
    {
        var product = await uow.ProductRepository.GetByIdAsync(request.Id);
        if (product is null)
        {
            throw new NotFoundException($"{request.Id} id'li ürün bulunamadı");
        }
        return product.Adapt<ProductResponse>();
    }
}


//Not: Db'de bulunamaması durumunda fırlatılacak bir exception tanımlıyoruz. Elbette bunun yeri Application.Exceptions klasörü
//ve namespace'i olmalı.

public class NotFoundException : Exception
{
    public NotFoundException(string? message="Veri bulunamadı"):base(message)
    {
     
    }
}