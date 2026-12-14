using ECommerce.Api.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {

        private readonly ShopSettingsOption _option;

        /*
          Program.cs'de 
             builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection(ShopSettingsOption.Section));
          
          satırı ile oluşturduğunuz ShopSettingsOption nesnesi, IOptions<ShopSettingsOption> instance'ı olarak buraya gönderilecek.
        */
        public ShopController(IOptions<ShopSettingsOption> option)
        {
            //Siz de bu nesnenin Value'sunu kendi nesneniz olarak alacaksınız:
            _option = option.Value;

        }
        [HttpGet()]
        public IActionResult Info()
        {
            //HTML - CSS - JS
            //200 - 404
            //Stream
            //File
            return Ok(_option);
        }

        [HttpGet("hata")]
        public IActionResult Hata()
        {
            throw new Exception("Bu hata bilerek fırlatıldı. Bakalım ne olacak?");
        }

    }
}
