using System;

namespace ECommerce.Application.Responses;

/*
  Bu response'u hiç bir yerde kullanmayacağız. Amacımız, mapster'ı nasıl  konfigüre edeceğimizi göstermek:
*/
public record ProductSample(int Id, string Name, string StockLevel);

