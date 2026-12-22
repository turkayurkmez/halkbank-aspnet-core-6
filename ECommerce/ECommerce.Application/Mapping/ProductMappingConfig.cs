using System;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;
using Mapster;

namespace ECommerce.Application.Mapping;

/*
  Mapster'ı konfigüre etmek için bunun gibi sınıflar yazmak zorunlu değil. Sadece kaynak ve hedef tipler arasında aynı isimli
  özellikleri eşleştirmek (mapping) yetiyorsa bu register yapılarına gerek bile yok.

  Yani sadece zorunlu olduğumuzda yapıyoruz.

  Eğer bunu yapmak gerektiğine karar verirseniz, bu yapılandırmayı DependencyInjection'a kaydetmeniz gerekir.
*/
public class ProductMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product,ProductSample>()
              .Map(dest=>dest.StockLevel, src => src.Stock > 50 ? "Green":"Red");
    }
}
