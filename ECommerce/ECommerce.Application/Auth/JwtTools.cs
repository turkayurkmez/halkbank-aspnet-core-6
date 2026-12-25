using System;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Application.Auth;

/*

Token ne zaman üretilecek?  
  Hem kişi login olduğunda 
  Hem de kayıt olduğunda
*/

public record AuthResponse(string AccessToken, DateTime ExpiresAt);  

public interface IJwtService
{
    AuthResponse CreateToken(AppUser user); 
}

public class JwtService : IJwtService
{
    public const string Issuer = "api.ecommerce";
    public const string Audience = "client.ecommerce";
    public const string SigningKey = "bu-ifade-gercekte-elbette-kodda-olmamalidir-belki-appsettings-belki-de-env-dosyasi";
    public const int AccessTokenMinutes =15;

    public AuthResponse CreateToken(AppUser user)
    {
        var expires = DateTime.Now.AddMinutes(AccessTokenMinutes);
        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
             Issuer = Issuer,
             Audience = Audience,
             IssuedAt = DateTime.Now,
             NotBefore = DateTime.Now,
             Expires = expires,
             Claims = new Dictionary<string, object>
             {
                [JwtRegisteredClaimNames.Sub] = user.Id,
                [JwtRegisteredClaimNames.Email] = user.Email,
                ["role"] = user.Roles[0],
                ["birthdate"] = user.BirthDate.ToString("yyyy-MM-dd"),
                ["name"] = user.FullName
             },

             SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256)            
        } ;


     


        var token = handler.CreateToken(descriptor);

        return new AuthResponse(token,expires);

    }
}