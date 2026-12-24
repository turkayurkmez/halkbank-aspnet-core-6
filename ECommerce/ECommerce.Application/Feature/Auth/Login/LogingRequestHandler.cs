using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Feature.Auth.Login;

public class LogingRequestHandler(InMemoryUserStore userStore, IJwtService jwtService) : IRequestHandler<LoginRequest, AuthResponse>
{
    public Task<AuthResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
         var user = userStore.ValidateUser(request.Email, request.Password);
         if (user == null)
         {
            throw new ArgumentException("Kullanıcı adı veya şifre yanlış!");
         }

         var response = jwtService.CreateToken(user);

         return Task.FromResult(response);
    }
}
