using System;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

//Veri modeli: Daha sonra db'de temsil edilecek her bir ürünün tanımı:
public class Product : IEntity
{
   public int Id { get; set; }
   
   [Required(ErrorMessage = "Bu alan zorunludur")]
   [MaxLength(200,ErrorMessage ="En fazla 200 karakter olabilir.")]
   [MinLength(2, ErrorMessage ="En az iki karekter")]
   public string Name { get; set; } = string.Empty;
   public string Sku { get; set; } = string.Empty;
   public decimal Price { get; set; }
   public int Stock { get; set; }
   public int CategoryId { get; set; }

   //1 ürünün 1 Kategorisi vardır.
   //Navigation Property:
   public Category? Category { get; set; }
}
