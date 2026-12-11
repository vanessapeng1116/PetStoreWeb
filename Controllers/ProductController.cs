using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Services;
using PetStoreWeb.Data;
using PetStoreWeb.Models;

namespace PetStoreWeb.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly InventoryNotificationService _notifService;

        public ProductController(ApplicationDbContext context, InventoryNotificationService notifService)
        {
            _context = context;
            _notifService = notifService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync();

            return View(products);
        }

        public record SubscribeRequest(int ProductId);

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubscribeRestock([FromBody] SubscribeRequest req)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var product = await _context.Products.FindAsync(req.ProductId);

            if (product == null) return NotFound(new { message = "找不到商品" });
            if (product.Stock > 0) return BadRequest(new { message = "商品目前有現貨，可直接加入購物車！" });

            var exists = await _context.RestockSubscriptions
                .AnyAsync(s => s.UserId == userId && s.ProductId == req.ProductId && !s.IsNotified);

            if (exists) return Ok(new { message = "您已經追蹤過此商品，補貨時會第一時間通知您！" });

            _context.RestockSubscriptions.Add(new RestockSubscription
            {
                UserId = userId,
                ProductId = req.ProductId
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "追蹤成功！商品補貨時將發送通知給您。" });
        }

        // 模擬後台補貨 API (測試用，正式環境請加上 [Authorize(Roles = "Admin")])
        [HttpPost]
        public async Task<IActionResult> RestockTest(int productId, int newStock)
        {
            await _notifService.UpdateProductStockAsync(productId, newStock);
            return Ok(new { message = $"商品 {productId} 庫存已更新為 {newStock}，並觸發相關通知。" });
        }
    }

    [Authorize]
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUnread()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var list = await _context.UserNotifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new { n.Id, n.Message, n.CreatedAt })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var unread = await _context.UserNotifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "已將所有通知標記為已讀" });
        }
    }
}
