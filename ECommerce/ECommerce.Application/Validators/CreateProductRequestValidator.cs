using System;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
   public CreateProductRequestValidator()
   {
       RuleFor(x=>x.Name)
              .NotEmpty().WithMessage("Ürün adını giriniz")
              .MaximumLength(200).WithMessage("Ürün adı en fazla 200 karakter olabilir")
              .MinimumLength(2).WithMessage("Ürün adı en az iki karakter olmalı");

       RuleFor(x=>x.Price)
             .GreaterThan(0).WithMessage("Fiyat pozitif bir değer olmalıdır");

       RuleFor(x=>x.Stock)
             .GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz");      

   }
}
