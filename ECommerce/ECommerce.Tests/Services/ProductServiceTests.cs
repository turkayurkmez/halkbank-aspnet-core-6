using System;
using ECommerce.Application.Feature.Products.Queries.GetProduct;
using ECommerce.Application.Services;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using FluentAssertions;
using MapsterMapper;
using Moq;

namespace ECommerce.Tests.Services;

public class ProductServiceTests
{
    //ProductService nesnesinin bağımlılıkları
    //1. IUnitOfWork
    //2. IProductRepository
    //3. Mapster

    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<IMapper> _mapper = new();

    private ProductService CreateSut()
    {
        _uow.Setup(u => u.ProductRepository).Returns(_products.Object);
        return new ProductService(_uow.Object);
    }

    [Fact]
    public async Task Olmayan_Product_Id_ile_GetProductById_NotFoundException_Firlatir()
    {
        int productId = 36;
        _products.Setup(p => p.GetByIdAsync(productId)).ReturnsAsync((Product?)null);
        var sut = CreateSut();


        var act = () => sut.GetProductAsync(productId);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*36*");




    }



}
