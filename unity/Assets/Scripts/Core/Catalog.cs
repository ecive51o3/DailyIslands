using System;
using System.Collections.Generic;

namespace DailyIsland.Core
{
    public static class Catalog
    {
        public static readonly int[] SignRewards = { 10, 20, 30, 40, 50, 60, 100 };

        public static readonly List<Product> Products = new List<Product>
        {
            new Product { Id = "P01", Name = "補給小包", Price = 35, LimitType = LimitType.Daily, Limit = 3 },
            new Product { Id = "P02", Name = "幸運抽獎券", Price = 85, LimitType = LimitType.Daily, Limit = 5 },
            new Product { Id = "P03", Name = "改名卡", Price = 120, LimitType = LimitType.Weekly, Limit = 1 },
            new Product { Id = "P04", Name = "海洋頭像框", Price = 250, LimitType = LimitType.Account, Limit = 1 },
            new Product { Id = "P05", Name = "島主稱號", Price = 300, LimitType = LimitType.Account, Limit = 1, RequiredTotalSignDays = 7 },
            new Product
            {
                Id = "P06", Name = "節慶禮盒", Price = 500, LimitType = LimitType.Account, Limit = 2, Discountable = false,
                SaleStart = new DateTime(2027, 1, 8, 10, 0, 0), SaleEnd = new DateTime(2027, 1, 10, 22, 0, 0)
            }
        };

        public static Product Find(string id) { return Products.Find(p => p.Id == id); }
    }
}
