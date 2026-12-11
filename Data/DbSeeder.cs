using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Models;

namespace PetStoreWeb.Data
{
    public static class DbSeeder
    {
        public static async Task SeedProductsAsync(ApplicationDbContext context)
        {
            var seedList = new List<Product>
            {
                // 貓咪商品
                new Product { PetType = "Cat", Name = "鮮嫩雞肉無膠主食罐 80g", Category = "主食罐", Price = 45, Stock = 8, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Chicken+Can" },
                new Product { PetType = "Cat", Name = "野生鮭魚化毛主食罐 80g", Category = "主食罐", Price = 52, Stock = 18, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Salmon+Can" },
                new Product { PetType = "Cat", Name = "原肉冷凍乾燥零食 - 虱目魚", Category = "凍乾", Price = 180, Stock = 0, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Freeze+Dried" },
                new Product { PetType = "Cat", Name = "北海道干貝雞丁凍乾 45g", Category = "凍乾", Price = 210, Stock = 6, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Scallop+Snack" },
                new Product { PetType = "Cat", Name = "極細低塵豆腐砂 7L", Category = "貓砂", Price = 250, Stock = 25, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Tofu+Litter" },
                new Product { PetType = "Cat", Name = "天然消臭礦砂 6kg", Category = "貓砂", Price = 290, Stock = 14, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Mineral+Sand" },

                // 狗狗商品
                new Product { PetType = "Dog", Name = "草飼牛肉高蛋白主食罐 170g", Category = "主食罐", Price = 75, Stock = 16, ImageUrl = "https://placehold.co/300x200/EBF5FB/2E86C1?text=Dog+Beef+Can" },
                new Product { PetType = "Dog", Name = "低敏鹿肉蔬果主食罐 170g", Category = "主食罐", Price = 82, Stock = 5, ImageUrl = "https://placehold.co/300x200/EBF5FB/2E86C1?text=Dog+Venison+Can" },
                new Product { PetType = "Dog", Name = "紐西蘭羊肝原肉凍乾 70g", Category = "凍乾", Price = 230, Stock = 12, ImageUrl = "https://placehold.co/300x200/EBF5FB/2E86C1?text=Dog+Lamb+Freeze+Dried" },
                new Product { PetType = "Dog", Name = "香烤雞軟骨潔牙零食 100g", Category = "潔牙零食", Price = 165, Stock = 0, ImageUrl = "https://placehold.co/300x200/EBF5FB/2E86C1?text=Dog+Chew+Snack" },
                new Product { PetType = "Dog", Name = "超吸水除臭尿布墊 M（50片）", Category = "居家清潔", Price = 320, Stock = 9, ImageUrl = "https://placehold.co/300x200/EBF5FB/2E86C1?text=Dog+Wee+Pad" },
                new Product { PetType = "Dog", Name = "植萃除臭散步拾便袋（8捲）", Category = "外出用品", Price = 150, Stock = 30, ImageUrl = "https://placehold.co/300x200/EBF5FB/2E86C1?text=Dog+Poop+Bags" }
            };

            var existingNames = await context.Products
                .Select(p => p.Name)
                .ToListAsync();

            var newItems = seedList
                .Where(s => !existingNames.Contains(s.Name))
                .ToList();

            if (newItems.Any())
            {
                context.Products.AddRange(newItems);
                await context.SaveChangesAsync();
            }
        }
    }
}
