using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Data;
using PetStoreWeb.Services;

namespace PetStoreWeb.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly InventoryNotificationService _notifService;

        public InventoryController(ApplicationDbContext context, InventoryNotificationService notifService)
        {
            _context = context;
            _notifService = notifService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.PetType)
                .ThenBy(p => p.Id)
                .ToListAsync();

            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int productId, int newStock)
        {
            if (newStock < 0)
            {
                TempData["InventoryMessage"] = "庫存不能小於 0。";
                return RedirectToAction(nameof(Index));
            }

            await _notifService.UpdateProductStockAsync(productId, newStock);
            TempData["InventoryMessage"] = $"已將商品 #{productId} 庫存更新為 {newStock}，並檢查補貨／低庫存通知。";
            return RedirectToAction(nameof(Index));
        }
    }
}
