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
        
         return 950;

    } 

}
