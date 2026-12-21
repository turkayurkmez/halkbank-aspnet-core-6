using System;

namespace ECommerce.Domain.Entities;

public interface IEntity
{
   //Bu interface'in amacı sadece sınıfları işaretlemektir.
    int Id { get; set; }
}
