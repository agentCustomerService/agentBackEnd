using agentCS.Domain.Entities;
using agentCS.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace agentCS.Infrastructure.Data
{
    public class FoodOrderingDbContext : IdentityDbContext<User>
    {
        public FoodOrderingDbContext(DbContextOptions<FoodOrderingDbContext> options) : base(options)
        {
        }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentRefund> PaymentRefunds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasMany(u => u.OwnedRestaurants)
                    .WithOne(r => r.Owner)
                    .HasForeignKey(r => r.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Orders)
                    .WithOne(o => o.Customer)
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Restaurant entity
            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Name)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(r => r.Description)
                    .HasMaxLength(1000);

                entity.Property(r => r.Address)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(r => r.PhoneNumber)
                    .HasMaxLength(20);

                entity.HasMany(r => r.MenuItems)
                    .WithOne(m => m.Restaurant)
                    .HasForeignKey(m => m.RestaurantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(r => r.Orders)
                    .WithOne(o => o.Restaurant)
                    .HasForeignKey(o => o.RestaurantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure MenuItem entity
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Name)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(m => m.Description)
                    .HasMaxLength(1000);

                entity.Property(m => m.Price)
                    .HasPrecision(10, 2);

                entity.HasMany(m => m.OrderItems)
                    .WithOne(oi => oi.MenuItem)
                    .HasForeignKey(oi => oi.MenuItemId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);

                entity.Property(o => o.TotalPrice)
                    .HasPrecision(10, 2);

                entity.Property(o => o.Notes)
                    .HasMaxLength(500);

                entity.HasMany(o => o.OrderItems)
                    .WithOne(oi => oi.Order)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(o => o.Payment)
                    .WithOne(p => p.Order)
                    .HasForeignKey<Payment>(p => p.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure OrderItem entity
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);

                entity.Property(oi => oi.UnitPrice)
                    .HasPrecision(10, 2);

                entity.Property(oi => oi.LineTotal)
                    .HasPrecision(10, 2);
            });

            // Configure Payment entity
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Amount)
                    .HasPrecision(10, 2);

                entity.Property(p => p.Currency)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(p => p.PaymentMethod)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(p => p.TransactionReference)
                    .HasMaxLength(255);

                entity.Property(p => p.UserId)
                    .IsRequired();

                entity.HasMany(p => p.Refunds)
                    .WithOne(r => r.Payment)
                    .HasForeignKey(r => r.PaymentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure PaymentRefund entity
            modelBuilder.Entity<PaymentRefund>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Amount)
                    .HasPrecision(10, 2);

                entity.Property(r => r.Reason)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(r => r.RefundedByAdminId)
                    .IsRequired();

                entity.Property(r => r.CreatedAt)
                    .IsRequired();
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Create default roles
            var adminRoleId = Guid.NewGuid().ToString();
            var customerRoleId = Guid.NewGuid().ToString();
            var ownerRoleId = Guid.NewGuid().ToString();

            var roles = new[]
            {
                new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = Guid.NewGuid().ToString() },
                new IdentityRole { Id = customerRoleId, Name = "Customer", NormalizedName = "CUSTOMER", ConcurrencyStamp = Guid.NewGuid().ToString() },
                new IdentityRole { Id = ownerRoleId, Name = "RestaurantOwner", NormalizedName = "RESTAURANTOWNER", ConcurrencyStamp = Guid.NewGuid().ToString() }
            };

            modelBuilder.Entity<IdentityRole>().HasData(roles);

            // Create sample users
            var hasher = new PasswordHasher<User>();

            // Admin user
            var adminUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "admin@foodordering.com",
                NormalizedUserName = "ADMIN@FOODORDERING.COM",
                Email = "admin@foodordering.com",
                NormalizedEmail = "ADMIN@FOODORDERING.COM",
                FirstName = "System",
                LastName = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123");

            // Restaurant owner user
            var ownerUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "owner@pizzaplace.com",
                NormalizedUserName = "OWNER@PIZZAPLACE.COM",
                Email = "owner@pizzaplace.com",
                NormalizedEmail = "OWNER@PIZZAPLACE.COM",
                FirstName = "John",
                LastName = "Doe",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };
            ownerUser.PasswordHash = hasher.HashPassword(ownerUser, "Owner@123");

            // Customer user
            var customerUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "customer@example.com",
                NormalizedUserName = "CUSTOMER@EXAMPLE.COM",
                Email = "customer@example.com",
                NormalizedEmail = "CUSTOMER@EXAMPLE.COM",
                FirstName = "Jane",
                LastName = "Smith",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };
            customerUser.PasswordHash = hasher.HashPassword(customerUser, "Customer@123");

            modelBuilder.Entity<User>().HasData(adminUser, ownerUser, customerUser);

            // Assign roles to users
            var adminUserRole = new IdentityUserRole<string> { UserId = adminUser.Id, RoleId = adminRoleId };
            var ownerUserRole = new IdentityUserRole<string> { UserId = ownerUser.Id, RoleId = ownerRoleId };
            var customerUserRole = new IdentityUserRole<string> { UserId = customerUser.Id, RoleId = customerRoleId };

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(adminUserRole, ownerUserRole, customerUserRole);

            // Create sample restaurant
            var restaurant = new Restaurant
            {
                Id = 1,
                OwnerId = ownerUser.Id,
                Name = "Pizza Palace",
                Description = "Authentic Italian pizzeria with wood-fired oven",
                Address = "123 Main Street, Downtown",
                PhoneNumber = "555-0100",
                IsApproved = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            modelBuilder.Entity<Restaurant>().HasData(restaurant);

            // Create sample menu items
            var menuItems = new[]
            {
                new MenuItem
                {
                    Id = 1,
                    RestaurantId = restaurant.Id,
                    Name = "Margherita Pizza",
                    Description = "Classic pizza with tomato, mozzarella, and basil",
                    Category = MenuItemCategory.Food,
                    Price = 12.99m,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new MenuItem
                {
                    Id = 2,
                    RestaurantId = restaurant.Id,
                    Name = "Pepperoni Pizza",
                    Description = "Pizza with generous pepperoni topping",
                    Category = MenuItemCategory.Food,
                    Price = 14.99m,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new MenuItem
                {
                    Id = 3,
                    RestaurantId = restaurant.Id,
                    Name = "Cola",
                    Description = "Ice-cold cola beverage",
                    Category = MenuItemCategory.Drink,
                    Price = 2.99m,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new MenuItem
                {
                    Id = 4,
                    RestaurantId = restaurant.Id,
                    Name = "Lemonade",
                    Description = "Fresh homemade lemonade",
                    Category = MenuItemCategory.Drink,
                    Price = 3.99m,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            modelBuilder.Entity<MenuItem>().HasData(menuItems);
        }
    }
}
