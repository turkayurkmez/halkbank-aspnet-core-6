using System;
using FluentValidation;

namespace ECommerce.Application.Feature.Auth.Login;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(l=>l.Email).NotEmpty().WithMessage("Eposta zorunludur");

        RuleFor(l=>l.Password).NotEmpty().WithMessage("Password boş olamaz");
    }
}
