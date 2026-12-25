using System;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Api.Authorization;


public record MinimumAgeRequirement(int MinimumAge): IAuthorizationRequirement;
public class MinimumAgeHandler (TimeProvider time) : AuthorizationHandler<MinimumAgeRequirement> //handler karar vericidir. Requirement ise gerekli veriyi tutar
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumAgeRequirement requirement)
    {
       var claim = context.User.FindFirst("birthdate")?.Value;
       if (DateOnly.TryParseExact(claim,"yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate))
       {
          var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
          if (calculateAge(birthDate,today) > requirement.MinimumAge)
          {
              context.Succeed(requirement);
          }

       }
       return Task.CompletedTask;
    }

    private int calculateAge(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (birthDate.AddYears(age) >= today)
        {
            age --;
        }
        return age;
    }
}
