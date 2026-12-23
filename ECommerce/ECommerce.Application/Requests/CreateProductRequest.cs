using System;
using System.ComponentModel.DataAnnotations;
using ECommerce.Domain.Entities;
using MediatR;

namespace ECommerce.Application.Requests;

/*
  {
  "name": "aa",
  "sku": "",
  "price": 1,
  "stock": 1,
  "categoryId": 1
  }
*/
public record CreateProductRequest(string Name, string Sku, decimal Price, int Stock, int CategoryId) :IRequest<CreateProductResponse> ;

public record CreateProductResponse(int Id, string Name, decimal Price)
{
   public DateTime CreatedDate { get; set; }
}
