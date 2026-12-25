using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Feature.Auth.Register;

public class RegisterUserCommandHandler(InMemoryUserStore userStore, IJwtService jwtService) : IRequestHandler<RegisterUserRequest, AuthResponse>
{
    public Task<AuthResponse> Handle(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var user = new AppUser(request.Email, request.Password, request.FullName,request.BirthDate, [AppRoles.Customer]);

        userStore.Add(user);
        var response = jwtService.CreateToken(user);

        return Task.FromResult(response);
    }
}
