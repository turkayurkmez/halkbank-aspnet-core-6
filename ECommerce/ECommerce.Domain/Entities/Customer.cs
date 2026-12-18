using System;

namespace ECommerce.Domain.Entities;

public class Customer : IEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    //Bir müşterinin çok Siparişi olabilir:
    public ICollection<Order> Orders {get; set;}

}
