using ECommerce.Application.Auth;
using ECommerce.Application.Feature.Products.Commands.CreateProduct;
using ECommerce.Application.Feature.Products.Queries.GetProduct;
using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize] //Tümü yasak
    public class ProductsController(
     NotificationService notificationService,
     IProductService productService,
     IValidator<CreateProductRequest> validator,
     IMediator mediator) : ControllerBase
    {
        //ProductsController nesnesinin sorumluluğu: 
        //Gelen istekleri karşılamak, 
        // işlemi yönlendirmek 
        // ve sonucu istemciye iletmek

        //[AllowAnonymous] 
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            //var service = new ProductService();

            return Ok(await productService.GetProductsAsync());
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var request = new GetProductByIdRequest(id);
            // var product = await productService.GetProductAsync(id);
            var response = await mediator.Send(request);
            // if (product is null)
            // {
            //     return NotFound(new { message = $"{id} id'li ürün bulunamadı" });
            // }
            return Ok(response);
        }

        [Authorize(Roles = AppRoles.Admin)] //Kimliği kanıtlanmamış kişiler (anonim) giremez!
        [HttpPost]    
        public async Task<IActionResult> AddProduct(CreateProductRequest productRequest)
        {
            // var service = new ProductService();
            //var validation = await validator.ValidateAsync(productRequest);
            // if (!validation.IsValid)
            // {
            //   return BadRequest(validation.Errors.Select(e => new { Ozellik = e.PropertyName, Hata = e.ErrorMessage }));
            //}
            // var created = await productService.AddProductAsync(productRequest);
            //var created = await createProductCommandHandler.HandleAsync(productRequest);
            var created = await mediator.Send(productRequest);
            await notificationService.NotifyAsync("satıcı@local.com", "yeni ürün eklendi");
            //yanıtın location özelliğinde: http://adres/api/products/8 adresi oluştur ve gönder:
            return CreatedAtAction(nameof(Get), routeValues: new { id = created.Id }, value: created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(new { message = "güncellemek istediğiniz id ile gönderdiğiniz ürün id'si farklı!" });
            }

            var updated = await productService.UpdateAsync(product);
            return Ok(updated);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await productService.DeleteAsync(id);
            if (isDeleted)
            {
                return NoContent();
            }
            return NotFound();
        }

        [HttpGet("categories/{categegoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categegoryId)
        {
            return Ok(await productService.GetProductsByCategoryAsync(categegoryId));
        }
    }
}
