using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Models;
using PetStoreWeb.Data;

namespace PetStoreWeb.Services
{
    public class InventoryNotificationService
    {
        private readonly ApplicationDbContext _context;

        public InventoryNotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. 當管理員更新商品庫存時觸發
        public async Task UpdateProductStockAsync(int productId, int newStock)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return;

            int oldStock = product.Stock;
            product.Stock = newStock;

            // 情境 A：原本沒貨 (0)，現在補貨 (> 0) -> 通知所有追蹤者
            if (oldStock == 0 && newStock > 0)
            {
                var subscribers = await _context.RestockSubscriptions
                    .Where(s => s.ProductId == productId && !s.IsNotified)
                    .ToListAsync();

                foreach (var sub in subscribers)
                {
                    _context.UserNotifications.Add(new UserNotification
                    {
                        UserId = sub.UserId,
                        Message = $"【補貨通知】您追蹤的「{product.Name}」已補貨上架，快來搶購！"
                    });
                    sub.IsNotified = true;
                }
            }

            // 情境 B：庫存降到小於 10 (且大於 0) -> 通知已加入購物車但尚未下單的用戶
            if (newStock > 0 && newStock < 10)
            {
                var cartUsers = await _context.CartItems
                    .Where(c => c.ProductId == productId && !c.LowStockNotified)
                    .ToListAsync();

                foreach (var item in cartUsers)
                {
                    _context.UserNotifications.Add(new UserNotification
                    {
                        UserId = item.UserId,
                        Message = $"【庫存告急】您購物車內的「{product.Name}」目前僅剩 {newStock} 件，建議盡快結帳！"
                    });
                    item.LowStockNotified = true;
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}