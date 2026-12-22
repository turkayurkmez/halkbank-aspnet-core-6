using System;
using ECommerce.Application.Requests;
using ECommerce.Domain.Contracts;
using FluentValidation;

namespace ECommerce.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
   public CreateProductRequestValidator(IUnitOfWork uow)
   {
       RuleFor(x=>x.Name)
              .NotEmpty().WithMessage("Ürün adını giriniz")
              .MaximumLength(200).WithMessage("Ürün adı en fazla 200 karakter olabilir")
              .MinimumLength(2).WithMessage("Ürün adı en az iki karakter olmalı");

       RuleFor(x=>x.Price)
             .GreaterThan(0).WithMessage("Fiyat pozitif bir değer olmalıdır");

       RuleFor(x=>x.Stock)
             .GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz");      


//Kural: Belirtilen kategori id, db'de olmalı. Yoksa hata vermeli.
      RuleFor(x=>x.CategoryId)
         .MustAsync(async(id, _)=> await uow.CategoryRepository.IsExistAsync(id) )
         .WithMessage(x=>$"{x.CategoryId} id'li kategori, Kategoriler tablosunda yok!");       


         RuleFor(x=>x.Sku)
         .NotEmpty().WithMessage("Sku değeri boş olamaz")
         .Matches("^[A-Z0-9-]{4,20}$").WithMessage("SKU sadece büyük harf, rakam ve - işareti içerebilir")
         .MustAsync(async (sku,_)=> (await uow.ProductRepository.ListAsync(p=>p.Sku == sku)).Count == 0)
         .WithMessage(x=>$"{x.Sku} SKU değeri başka bir ürün için kullanılıyor");

   }
}
