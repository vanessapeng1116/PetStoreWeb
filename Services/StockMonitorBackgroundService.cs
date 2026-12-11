using PetStoreWeb.Data;
using PetStoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace PetStoreWeb.Services
{
    public class StockMonitorBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<StockMonitorBackgroundService> _logger;

        public StockMonitorBackgroundService(IServiceProvider serviceProvider, ILogger<StockMonitorBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var twoHoursAgo = DateTime.UtcNow.AddHours(-2);

                    // 找出加入購物車超過 2 小時未下單、庫存 < 10 且尚未通知的項目
                    var pendingItems = await context.CartItems
                        .Include(c => c.Product)
                        .Where(c => !c.LowStockNotified 
                                 && c.AddedAt <= twoHoursAgo 
                                 && c.Product.Stock > 0 
                                 && c.Product.Stock < 10)
                        .ToListAsync(stoppingToken);

                    foreach (var item in pendingItems)
                    {
                        context.UserNotifications.Add(new UserNotification
                        {
                            UserId = item.UserId,
                            Message = $"【購物車提醒】您放入購物車的「{item.Product.Name}」尚未結帳，目前庫存僅剩 {item.Product.Stock} 件！"
                        });
                        item.LowStockNotified = true;
                    }

                    if (pendingItems.Any())
                    {
                        await context.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation($"背景排程已發送 {pendingItems.Count} 筆低庫存購物車提醒。");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "背景庫存巡檢發生錯誤");
                }

                // 每 30 分鐘巡檢一次
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}