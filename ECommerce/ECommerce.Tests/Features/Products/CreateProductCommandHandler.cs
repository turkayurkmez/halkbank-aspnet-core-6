using System;
using ECommerce.Application.Feature.Products.Commands.CreateProduct;
using ECommerce.Application.Requests;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace ECommerce.Tests.Features.Products;

public class CreateProductCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IRepository<Category>> _categories=new();
    private readonly Mock<IProductRepository> _products=new();

    private readonly CreateProductRequest request = new CreateProductRequest("Test-Product","TST-100",100m,10,1);

    private CreateProductCommandHandler CreateSut()
    {
        _uow.Setup(u=>u.ProductRepository).Returns(_products.Object);
        _uow.Setup(u=>u.CategoryRepository).Returns(_categories.Object);

        return new CreateProductCommandHandler(_uow.Object);
    }

    [Fact]
    public async Task CreateProductCommandHandler_Returns_Dto()
    {
        var sut = CreateSut();

        var act = await sut.Handle(request, CancellationToken.None);

        act.Should().BeOfType<CreateProductResponse>();
    }
}
