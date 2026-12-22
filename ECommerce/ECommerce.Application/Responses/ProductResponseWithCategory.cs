using System;

namespace ECommerce.Application.Responses;

/*
  {
    "id": 1,
    "name": "Bluetooth klavye",
    "sku": "ELK-001",
    "price": 1500,
    "stock": 10,
    "categoryName": "Elektronik"
     
  }
*/
public record ProductResponseWithCategory(int Id, string Name, string Sku, decimal Price, int Stock, string CategoryName);

