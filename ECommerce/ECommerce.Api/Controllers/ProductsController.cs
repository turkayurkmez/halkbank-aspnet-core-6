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


        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await productService.GetProductAsync(id);
            if (product is null)
            {
                return NotFound(new {message=$"{id} id'li ürün bulunamadı"});
            }
            return Ok(product);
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
            //yanıtın location özelliğinde: http://adres/api/products/8 adresi oluştur ve gönder:
            return CreatedAtAction(nameof(Get), routeValues: new { id = product.Id }, value: product);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(new {message="güncellemek istediğiniz id ile gönderdiğiniz ürün id'si farklı!"});
            }
            
            var updated =  await productService.UpdateAsync(product);
            return Ok(updated);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
             var isDeleted = await productService.DeleteAsync(id);
             if (isDeleted)
             {
                return NoContent();
             }
             return BadRequest();
        }
    }
}
