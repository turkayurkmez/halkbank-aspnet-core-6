using System;
using ECommerce.Application.Feature.Products.Queries.GetProduct;
using FluentValidation;

namespace ECommerce.Api.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{

    public async Task InvokeAsync(HttpContext httpContext)
    {
        //Uygulamanın herhangi bir yerinde bir Exception throw edildiğinde, bu middleware yakalayacak ve gereken işlemleri yapacak:

        try
        {
            //sonraki middleware ve endpoint'leri try içine aldık:
            await next(httpContext);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors.GroupBy(e=>e.PropertyName)
                                  .ToDictionary(g=>g.Key, g=>g.Select(e=>e.ErrorMessage).ToArray());

            await Results.ValidationProblem(errors).ExecuteAsync(httpContext);                      
        }
        catch(NotFoundException ex)
        {
            await Results.NotFound(new {message = ex.Message}).ExecuteAsync(httpContext);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,"İşlenmeyen hata: {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

            if (httpContext.Response.HasStarted)
            {
                throw;
            }

            httpContext.Response.StatusCode  = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(new {error = "Beklenmeyen bir hata meydana geldi..."});          
        
        }
    }
}
