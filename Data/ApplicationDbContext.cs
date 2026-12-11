using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Models;

namespace PetStoreWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<RestockSubscription> RestockSubscriptions => Set<RestockSubscription>();
        public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Product>().HasData(
                new Product { Id = 1, PetType = "Cat", Name = "鮮嫩雞肉無膠主食罐 80g", Category = "主食罐", Price = 45, Stock = 8, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Chicken+Can" },
                new Product { Id = 2, PetType = "Cat", Name = "原肉冷凍乾燥零食 - 虱目魚", Category = "凍乾", Price = 180, Stock = 0, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Freeze+Dried" },
                new Product { Id = 3, PetType = "Cat", Name = "極細低塵豆腐砂 7L", Category = "貓砂", Price = 250, Stock = 25, ImageUrl = "https://placehold.co/300x200/FDEBD0/E67E22?text=Tofu+Litter" }
            );
        }
    }
}
