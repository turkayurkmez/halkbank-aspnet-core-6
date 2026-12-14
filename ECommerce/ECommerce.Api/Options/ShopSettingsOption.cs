using System;

namespace ECommerce.Api.Options;

public class ShopSettingsOption
{
    /*
      "ShopSettings": {
     "StoreName": "ECommerce",
     "Currency": "USD",
     "MaxOrderItems": 15
   }
    */

    public const string Section= "ShopSettings";

    public string StoreName { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public int MaxOrderItems { get; set; }
}
