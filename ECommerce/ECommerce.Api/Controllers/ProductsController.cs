using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(NotificationService notificationService, IProductService productService) : ControllerBase
    {
        //ProductsController nesnesinin sorumluluğu: 
        //Gelen istekleri karşılamak, 
        // işlemi yönlendirmek 
        // ve sonucu istemciye iletmek

        [HttpGet]    
        public async Task<IActionResult> GetProducts()
        {
            //var service = new ProductService();
          
            return Ok(await productService.GetProductsAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
           // var service = new ProductService();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await productService.AddProductAsync(product);
            await notificationService.NotifyAsync("satıcı@local.com", "yeni ürün eklendi");
            return Ok(product);
        }
    }
}
