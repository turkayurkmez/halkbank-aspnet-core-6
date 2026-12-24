using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Feature.Auth.Login;

public record LoginRequest(string Email, string Password): IRequest<AuthResponse>;

