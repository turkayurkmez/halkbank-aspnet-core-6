using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Feature.Auth.Register;

public record RegisterUserRequest(string Email, string Password, string FullName, DateOnly BirthDate) : IRequest<AuthResponse>;
