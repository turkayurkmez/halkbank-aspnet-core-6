using System;
using MediatR;

namespace ECommerce.Application.Feature.Products.Queries.GetProduct;

public record GetProductByIdRequest(int Id) : IRequest<ProductResponse>;

public record ProductResponse(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId);

