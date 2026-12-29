using System;
using System.Runtime.Serialization;

namespace ECommerce.Domain.Entities;

public class Order : IEntity
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }

    public decimal CalculateTotal()
    {
         int minQuantity = 10;
         decimal discountRate = 0.05m;
         
         var quantity = OrderItems.Sum(p=>p.Quantity);
         var total = OrderItems.Sum(p=>p.Quantity * p.UnitPrice);
         
         return quantity >= minQuantity ? total * (1-discountRate) : total;


         

    } 

}
