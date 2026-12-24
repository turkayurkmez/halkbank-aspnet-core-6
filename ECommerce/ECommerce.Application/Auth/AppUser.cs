using System;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Application.Auth;

//Not: db kullanmayacağız. Onun yerine fake data kullanacağız.
public record AppUser(string Email, string Password, string FullName, DateOnly BirthDate, string[] Roles)
{
    public int Id { get; set; }
}

public class AppRoles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}

public class InMemoryUserStore
{
    private readonly ConcurrentDictionary<int, AppUser> _users = new ConcurrentDictionary<int, AppUser>();

    public InMemoryUserStore()
    {
        Add(new AppUser("admin@shop.local","Pass!123","Yönetici", new DateOnly(1980,1,1), [AppRoles.Admin]));
        Add(new AppUser("nuray@shop.local","Pass!123","Nuray Yılmaz", new DateOnly(1990,1,1), [AppRoles.Customer]));
        Add(new AppUser("eray@shop.local","Pass!123","Eray Göktürk", new DateOnly(2010,1,1), [AppRoles.Customer]));
    }

    public void Add(AppUser user)
    {
        user.Id = _users.Count == 0? 1 :  _users.Max(x => x.Key) + 1;
        if (!_users.TryAdd(user.Id, user))
        {
            throw new Exception("Kullanıcı eklenemdi");
        }
    }

    public AppUser? ValidateUser(string email, string password)
    {
        var result = _users.FirstOrDefault(u=>u.Value.Email == email && u.Value.Password == password);
        if (_users.TryGetValue(result.Key,out AppUser user))
        {
            return user;
        }
        return null;
    }
}