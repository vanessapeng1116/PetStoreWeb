using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Data;
using PetStoreWeb.Models;

namespace PetStoreWeb.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var items = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .AsNoTracking()
                .ToListAsync();

            return View(items);
        }

        public record AddCartRequest(int ProductId, int Quantity);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromBody] AddCartRequest req)
        {
            if (req.Quantity <= 0) return BadRequest(new { message = "數量必須大於 0" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var product = await _context.Products.FindAsync(req.ProductId);

            if (product == null) return NotFound(new { message = "找不到該商品" });
            if (product.Stock < req.Quantity) return BadRequest(new { message = "庫存不足，無法加入購物車" });

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == req.ProductId);

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = req.ProductId,
                    Quantity = req.Quantity
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += req.Quantity;
            }

            if (product.Stock < 10 && !cartItem.LowStockNotified)
            {
                _context.UserNotifications.Add(new UserNotification
                {
                    UserId = userId,
                    Message = $"【庫存緊張】您加入購物車的「{product.Name}」目前僅剩 {product.Stock} 件，請盡快結帳！"
                });
                cartItem.LowStockNotified = true;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "已成功加入購物車！" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any()) return BadRequest(new { message = "購物車是空的" });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var item in cartItems)
                {
                    if (item.Product.Stock < item.Quantity)
                    {
                        return BadRequest(new { message = $"商品「{item.Product.Name}」庫存不足，目前僅剩 {item.Product.Stock} 件" });
                    }

                    item.Product.Stock -= item.Quantity;

                    if (item.Product.Stock > 0 && item.Product.Stock < 10)
                    {
                        var otherCartUsers = await _context.CartItems
                            .Where(c => c.ProductId == item.ProductId && c.UserId != userId && !c.LowStockNotified)
                            .ToListAsync();

                        foreach (var other in otherCartUsers)
                        {
                            _context.UserNotifications.Add(new UserNotification
                            {
                                UserId = other.UserId,
                                Message = $"【庫存告急】您購物車內的「{item.Product.Name}」剛被搶購，目前僅剩 {item.Product.Stock} 件！"
                            });
                            other.LowStockNotified = true;
                        }
                    }
                }

                _context.CartItems.RemoveRange(cartItems);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "結帳成功！感謝您的購買。" });
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return Conflict(new { message = "商品太搶手，庫存剛剛已變動，請重新確認購物車數量後再試！" });
            }
        }
    }
}
