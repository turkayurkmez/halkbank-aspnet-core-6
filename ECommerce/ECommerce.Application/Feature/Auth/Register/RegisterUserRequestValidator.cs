using System;
using FluentValidation;

namespace ECommerce.Application.Feature.Auth.Register;

public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(r=>r.BirthDate)
             .Must(d => d <= DateOnly.FromDateTime(DateTime.Today) ).WithMessage("Doğum tarihi gelecekte olamaz");

        
        RuleFor(r=> r.Email)
             .NotEmpty().WithMessage("Eposta adresini boş bırakmayın")
             .EmailAddress().WithMessage("Eposta formatı geçersiz");

    }
}
