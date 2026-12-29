using System;
using ECommerce.Domain.Entities;
using FluentAssertions;

namespace ECommerce.Tests.Domain;

public class OrderTests
{
    [Fact]
   public void Adet_En_az_10_Oldugunda_CalculateTotal_Yuzde_5_Indirim_Uygular()
    {
        //Arrange (hazırlık):
        var order = new Order
        {
            OrderItems = [new OrderItem { ProductId=1, Quantity=10, UnitPrice=100m}]
        };

        //Act (eylem)

        var total = order.CalculateTotal();

        //Assert (beklenti)
        total.Should().Be(950m);
    }

    [Fact]
    public void Adet_10_dan_az_ise_CalcTotal_Indirim_Uygulamaz()
    {
         //Arrange (hazırlık):
        var order = new Order
        {
            OrderItems = [new OrderItem { ProductId=1, Quantity=5, UnitPrice=100m}]
        };

        //Act (eylem)

        var total = order.CalculateTotal();

        //Assert (beklenti)
        total.Should().Be(500m);
    }

    [Fact]
    public void Farkli_Urunlerden_Toplam_10_Adet_oldugunda_Yuzde_5_Indirim_Uygular()
    {
          var order = new Order
        {
            OrderItems = [
                new OrderItem { ProductId=1, Quantity=6, UnitPrice=100m},
                new OrderItem { ProductId=2, Quantity=4, UnitPrice=50m},

            ]
        };

       var total = order.CalculateTotal();

        //Assert (beklenti)
        total.Should().Be(760m);


    }


}
