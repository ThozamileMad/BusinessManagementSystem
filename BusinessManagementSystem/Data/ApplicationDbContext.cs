using BusinessManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        )
            : base(options)
        {
        }

        public DbSet<Business> Businesses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserOrganization> UserOrganizations { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships

            // One Business can have many UserOrganizations
            modelBuilder.Entity<Business>()
                .HasMany(b => b.UserOrganizations)
                .WithOne(uo => uo.Business)
                .HasForeignKey(uo => uo.BusinessId);

            // One User can have many UserOrganizations
            modelBuilder.Entity<User>()
                .HasMany(u => u.UserOrganizations)
                .WithOne(uo => uo.User)
                .HasForeignKey(uo => uo.UserId);

            // One Role can have many UserOrganizations
            modelBuilder.Entity<Role>()
                .HasMany(r => r.UserOrganizations)
                .WithOne(uo => uo.Role)
                .HasForeignKey(uo => uo.RoleId);

            // One Business can have many Products
            modelBuilder.Entity<Business>()
                .HasMany(b => b.Products)
                .WithOne(p => p.Business)
                .HasForeignKey(p => p.BusinessId);

            // One Business can have many Categories
            modelBuilder.Entity<Business>()
                .HasMany(b => b.Categories)
                .WithOne(c => c.Business)
                .HasForeignKey(c => c.BusinessId);

            // One Category can have many Products
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // One Business can have many Sales
            modelBuilder.Entity<Business>()
                .HasMany(b => b.Sales)
                .WithOne(s => s.Business)
                .HasForeignKey(s => s.BusinessId);

            // One User can have many Sales
            modelBuilder.Entity<User>()
                .HasMany(u => u.Sales)
                .WithOne(s => s.User)
                .HasForeignKey(s => s.UserId);

            // One Sale can have many SaleItems
            modelBuilder.Entity<Sale>()
                .HasMany(s => s.SaleItems)
                .WithOne(si => si.Sale)
                .HasForeignKey(si => si.SaleId);

            // One Product can have many SaleItems
            modelBuilder.Entity<Product>()
                .HasMany(p => p.SaleItems)
                .WithOne(si => si.Product)
                .HasForeignKey(si => si.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Dummy Data 
            modelBuilder.Entity<Business>()
                .HasData(
                    new Business { Id = 1, BusinessName = "Madela Traders", Email = "info@madelatraders.co.za", PhoneNumber = "0115550101", Address = "12 Vilakazi Street, Soweto, Johannesburg", CreatedAt = new DateTime(2026, 1, 10), IsActive = true },
                    new Business { Id = 2, BusinessName = "Lexxis Café", Email = "hello@lexxiscafe.co.za", PhoneNumber = "0115550202", Address = "45 Rivonia Road, Sandton, Johannesburg", CreatedAt = new DateTime(2026, 2, 15), IsActive = true },
                    new Business { Id = 3, BusinessName = "Soweto Hardware", Email = "sales@sowetohardware.co.za", PhoneNumber = "0115550303", Address = "88 Chris Hani Road, Soweto, Johannesburg", CreatedAt = new DateTime(2026, 3, 20), IsActive = true }
                );

            modelBuilder.Entity<Role>()
                .HasData(
                    new Role { Id = 1, Name = "Owner", Description = "Full access to the business" },
                    new Role { Id = 2, Name = "Manager", Description = "Manages products, categories and sales" },
                    new Role { Id = 3, Name = "Cashier", Description = "Can process sales only" }
                );

            modelBuilder.Entity<User>()
                .HasData(
                    new User { Id = 1, FirstName = "Thozamile", LastName = "Madela", Email = "thozamile@example.com", PasswordHash = "$2a$11$K1xYc0dummyHashOneAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", CreatedAt = new DateTime(2026, 1, 5), IsActive = true },
                    new User { Id = 2, FirstName = "Lerato", LastName = "Mokoena", Email = "lerato@example.com", PasswordHash = "$2a$11$K1xYc0dummyHashTwoAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", CreatedAt = new DateTime(2026, 1, 12), IsActive = true },
                    new User { Id = 3, FirstName = "Sipho", LastName = "Dlamini", Email = "sipho@example.com", PasswordHash = "$2a$11$K1xYc0dummyHashThreeAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", CreatedAt = new DateTime(2026, 2, 10), IsActive = true },
                    new User { Id = 4, FirstName = "Naledi", LastName = "Khumalo", Email = "naledi@example.com", PasswordHash = "$2a$11$K1xYc0dummyHashFourAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", CreatedAt = new DateTime(2026, 2, 18), IsActive = true },
                    new User { Id = 5, FirstName = "Kagiso", LastName = "Naidoo", Email = "kagiso@example.com", PasswordHash = "$2a$11$K1xYc0dummyHashFiveAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", CreatedAt = new DateTime(2026, 3, 18), IsActive = true }
                );

            modelBuilder.Entity<UserOrganization>()
                .HasData(
                    new UserOrganization { Id = 1, UserId = 1, BusinessId = 1, RoleId = 1, JoinedAt = new DateTime(2026, 1, 10), IsActive = true },
                    new UserOrganization { Id = 2, UserId = 2, BusinessId = 1, RoleId = 3, JoinedAt = new DateTime(2026, 1, 15), IsActive = true },
                    new UserOrganization { Id = 3, UserId = 3, BusinessId = 2, RoleId = 1, JoinedAt = new DateTime(2026, 2, 15), IsActive = true },
                    new UserOrganization { Id = 4, UserId = 4, BusinessId = 2, RoleId = 2, JoinedAt = new DateTime(2026, 2, 20), IsActive = true },
                    new UserOrganization { Id = 5, UserId = 5, BusinessId = 3, RoleId = 1, JoinedAt = new DateTime(2026, 3, 20), IsActive = true },
                    new UserOrganization { Id = 6, UserId = 1, BusinessId = 3, RoleId = 2, JoinedAt = new DateTime(2026, 3, 25), IsActive = true }
                );

            modelBuilder.Entity<Category>()
                .HasData(
                    new Category { Id = 1, BusinessId = 1, Name = "Groceries", Description = "Everyday pantry staples" },
                    new Category { Id = 2, BusinessId = 1, Name = "Beverages", Description = "Cold drinks and water" },
                    new Category { Id = 3, BusinessId = 2, Name = "Coffee", Description = "Beans, grounds and instant coffee" },
                    new Category { Id = 4, BusinessId = 2, Name = "Pastries", Description = "Freshly baked goods" },
                    new Category { Id = 5, BusinessId = 3, Name = "Tools", Description = "Hand and power tools" },
                    new Category { Id = 6, BusinessId = 3, Name = "Paint", Description = "Paint and painting accessories" }
                );

            modelBuilder.Entity<Product>()
                .HasData(
                    new Product { Id = 1, BusinessId = 1, CategoryId = 1, ProductName = "Maize Meal 5kg", Description = "Super fine white maize meal", SKU = "GRC-001", PurchasePrice = 45.00m, SellingPrice = 62.99m, QuantityInStock = 120, CreatedAt = new DateTime(2026, 1, 20), IsActive = true },
                    new Product { Id = 2, BusinessId = 1, CategoryId = 1, ProductName = "Sunflower Oil 2L", Description = "Refined sunflower cooking oil", SKU = "GRC-002", PurchasePrice = 55.00m, SellingPrice = 74.50m, QuantityInStock = 80, CreatedAt = new DateTime(2026, 1, 20), IsActive = true },
                    new Product { Id = 3, BusinessId = 1, CategoryId = 2, ProductName = "Cola 2L", Description = "Carbonated soft drink", SKU = "BEV-001", PurchasePrice = 18.00m, SellingPrice = 27.99m, QuantityInStock = 200, CreatedAt = new DateTime(2026, 1, 22), IsActive = true },
                    new Product { Id = 4, BusinessId = 1, CategoryId = 2, ProductName = "Mineral Water 500ml", Description = "Still spring water", SKU = "BEV-002", PurchasePrice = 5.00m, SellingPrice = 9.99m, QuantityInStock = 300, CreatedAt = new DateTime(2026, 1, 22), IsActive = true },
                    new Product { Id = 5, BusinessId = 2, CategoryId = 3, ProductName = "Espresso Beans 1kg", Description = "Dark roast whole beans", SKU = "COF-001", PurchasePrice = 180.00m, SellingPrice = 260.00m, QuantityInStock = 40, CreatedAt = new DateTime(2026, 2, 25), IsActive = true },
                    new Product { Id = 6, BusinessId = 2, CategoryId = 3, ProductName = "Instant Cappuccino Sachet", Description = "Single serve cappuccino sachet", SKU = "COF-002", PurchasePrice = 12.00m, SellingPrice = 22.00m, QuantityInStock = 150, CreatedAt = new DateTime(2026, 2, 25), IsActive = true },
                    new Product { Id = 7, BusinessId = 2, CategoryId = 4, ProductName = "Butter Croissant", Description = "Freshly baked butter croissant", SKU = "PST-001", PurchasePrice = 8.00m, SellingPrice = 18.00m, QuantityInStock = 60, CreatedAt = new DateTime(2026, 3, 1), IsActive = true },
                    new Product { Id = 8, BusinessId = 2, CategoryId = 4, ProductName = "Blueberry Muffin", Description = "Large blueberry muffin", SKU = "PST-002", PurchasePrice = 10.00m, SellingPrice = 22.00m, QuantityInStock = 50, CreatedAt = new DateTime(2026, 3, 1), IsActive = true },
                    new Product { Id = 9, BusinessId = 3, CategoryId = 5, ProductName = "Claw Hammer", Description = "450g steel claw hammer", SKU = "TLS-001", PurchasePrice = 70.00m, SellingPrice = 119.99m, QuantityInStock = 35, CreatedAt = new DateTime(2026, 3, 28), IsActive = true },
                    new Product { Id = 10, BusinessId = 3, CategoryId = 5, ProductName = "Cordless Drill 18V", Description = "18V cordless drill with battery", SKU = "TLS-002", PurchasePrice = 650.00m, SellingPrice = 949.00m, QuantityInStock = 15, CreatedAt = new DateTime(2026, 3, 28), IsActive = true },
                    new Product { Id = 11, BusinessId = 3, CategoryId = 6, ProductName = "White Paint 5L", Description = "Interior PVA white paint", SKU = "PNT-001", PurchasePrice = 210.00m, SellingPrice = 329.99m, QuantityInStock = 25, CreatedAt = new DateTime(2026, 4, 2), IsActive = true },
                    new Product { Id = 12, BusinessId = 3, CategoryId = 6, ProductName = "Paint Roller Set", Description = "Roller, tray and brush set", SKU = "PNT-002", PurchasePrice = 45.00m, SellingPrice = 79.99m, QuantityInStock = 40, CreatedAt = new DateTime(2026, 4, 2), IsActive = true }
                );

            modelBuilder.Entity<Sale>()
                .HasData(
                    new Sale { Id = 1, BusinessId = 1, UserId = 2, SaleDate = new DateTime(2026, 11, 1, 10, 15, 0, DateTimeKind.Utc), TotalAmount = 209.95m, Status = "Completed", PaymentMethod = "Cash" },
                    new Sale { Id = 2, BusinessId = 1, UserId = 1, SaleDate = new DateTime(2026, 11, 3, 14, 30, 0, DateTimeKind.Utc), TotalAmount = 134.44m, Status = "Completed", PaymentMethod = "Card" },
                    new Sale { Id = 3, BusinessId = 2, UserId = 4, SaleDate = new DateTime(2026, 11, 5, 8, 45, 0, DateTimeKind.Utc), TotalAmount = 332.00m, Status = "Completed", PaymentMethod = "Card" },
                    new Sale { Id = 4, BusinessId = 2, UserId = 3, SaleDate = new DateTime(2026, 11, 7, 11, 20, 0, DateTimeKind.Utc), TotalAmount = 154.00m, Status = "Pending", PaymentMethod = "EFT" },
                    new Sale { Id = 5, BusinessId = 3, UserId = 5, SaleDate = new DateTime(2026, 11, 9, 9, 5, 0, DateTimeKind.Utc), TotalAmount = 319.97m, Status = "Completed", PaymentMethod = "Cash" },
                    new Sale { Id = 6, BusinessId = 3, UserId = 1, SaleDate = new DateTime(2026, 11, 12, 15, 50, 0, DateTimeKind.Utc), TotalAmount = 1608.98m, Status = "Completed", PaymentMethod = "Card" }
                );

            modelBuilder.Entity<SaleItem>()
                .HasData(
                    new SaleItem { Id = 1, SaleId = 1, ProductId = 1, Quantity = 2, UnitPrice = 62.99m, SubTotal = 125.98m },
                    new SaleItem { Id = 2, SaleId = 1, ProductId = 3, Quantity = 3, UnitPrice = 27.99m, SubTotal = 83.97m },
                    new SaleItem { Id = 3, SaleId = 2, ProductId = 2, Quantity = 1, UnitPrice = 74.50m, SubTotal = 74.50m },
                    new SaleItem { Id = 4, SaleId = 2, ProductId = 4, Quantity = 6, UnitPrice = 9.99m, SubTotal = 59.94m },
                    new SaleItem { Id = 5, SaleId = 3, ProductId = 5, Quantity = 1, UnitPrice = 260.00m, SubTotal = 260.00m },
                    new SaleItem { Id = 6, SaleId = 3, ProductId = 7, Quantity = 4, UnitPrice = 18.00m, SubTotal = 72.00m },
                    new SaleItem { Id = 7, SaleId = 4, ProductId = 6, Quantity = 5, UnitPrice = 22.00m, SubTotal = 110.00m },
                    new SaleItem { Id = 8, SaleId = 4, ProductId = 8, Quantity = 2, UnitPrice = 22.00m, SubTotal = 44.00m },
                    new SaleItem { Id = 9, SaleId = 5, ProductId = 9, Quantity = 2, UnitPrice = 119.99m, SubTotal = 239.98m },
                    new SaleItem { Id = 10, SaleId = 5, ProductId = 12, Quantity = 1, UnitPrice = 79.99m, SubTotal = 79.99m },
                    new SaleItem { Id = 11, SaleId = 6, ProductId = 10, Quantity = 1, UnitPrice = 949.00m, SubTotal = 949.00m },
                    new SaleItem { Id = 12, SaleId = 6, ProductId = 11, Quantity = 2, UnitPrice = 329.99m, SubTotal = 659.98m }
                );
        }
    }
}
