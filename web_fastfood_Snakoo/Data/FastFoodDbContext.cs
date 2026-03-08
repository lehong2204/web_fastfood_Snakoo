using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Models;
using System;

namespace web_fastfood_Snakoo.Data
{
    public class FastFoodDbContext : DbContext
    {
        public FastFoodDbContext(DbContextOptions<FastFoodDbContext> options)
            : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<FoodReview> FoodReviews { get; set; }
        public DbSet<FoodPriceHistory> FoodPriceHistories { get; set; }
        public DbSet<Combo> Combos { get; set; }
        public DbSet<ComboDetail> ComboDetails { get; set; }
        public DbSet<ComboReview> ComboReviews { get; set; }
        public DbSet<ComboPriceHistory> ComboPriceHistories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<FoodImage> FoodImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ComboDetail>()
                .HasKey(x => new { x.ComboId, x.FoodId });

            // ===== ROLES =====
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Customer" }
            );

            // ===== USERS (5) =====
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FullName = "Admin", Email = "admin@ff.com", PasswordHash = "123", Phone = "090000001", Address = "HCM", Avatar = null, RoleId = 1, CreatedAt = new DateTime(2025, 1, 1), IsActive = true },
                new User { UserId = 2, FullName = "Nguyen Van A", Email = "a@ff.com", PasswordHash = "123", Phone = "090000002", Address = "HCM", Avatar = null, RoleId = 2, CreatedAt = new DateTime(2025, 1, 2), IsActive = true },
                new User { UserId = 3, FullName = "Tran Van B", Email = "b@ff.com", PasswordHash = "123", Phone = "090000003", Address = "HN", Avatar = null, RoleId = 2, CreatedAt = new DateTime(2025, 1, 3), IsActive = true },
                new User { UserId = 4, FullName = "Le Van C", Email = "c@ff.com", PasswordHash = "123", Phone = "090000004", Address = "DN", Avatar = null, RoleId = 2, CreatedAt = new DateTime(2025, 1, 4), IsActive = true },
                new User { UserId = 5, FullName = "Pham Van D", Email = "d@ff.com", PasswordHash = "123", Phone = "090000005", Address = "CT", Avatar = null, RoleId = 2, CreatedAt = new DateTime(2025, 1, 5), IsActive = true }
            );

            // ===== CATEGORIES (5) =====
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Burger", Description = "Burger các loại", IsActive = true },
                new Category { CategoryId = 2, CategoryName = "Gà rán", Description = "Gà chiên giòn", IsActive = true },
                new Category { CategoryId = 3, CategoryName = "Pizza", Description = "Pizza mini", IsActive = true },
                new Category { CategoryId = 4, CategoryName = "Nước uống", Description = "Đồ uống", IsActive = true },
                new Category { CategoryId = 5, CategoryName = "Món phụ", Description = "Ăn kèm", IsActive = true }
            );

            // ===== FOODS (5) =====
            modelBuilder.Entity<Food>().HasData(
                new Food { FoodId = 1, FoodName = "Burger Bò", Price = 45000, Description = "Burger bò phô mai", Image = "burgerbo.png", CategoryId = 1, AverageRating = 4.5, ReviewCount = 2, IsActive = true },
                new Food { FoodId = 2, FoodName = "Burger Gà", Price = 40000, Description = "Burger gà giòn", Image = "burgerga.png", CategoryId = 1, AverageRating = 4.0, ReviewCount = 1, IsActive = true },
                new Food { FoodId = 3, FoodName = "Gà rán", Price = 35000, Description = "Gà chiên cay", Image = "ga_ran.png", CategoryId = 2, AverageRating = 5.0, ReviewCount = 1, IsActive = true },
                new Food { FoodId = 4, FoodName = "Pizza Mini", Price = 60000, Description = "Pizza phô mai", Image = "pizaa.png", CategoryId = 3, AverageRating = 0, ReviewCount = 0, IsActive = true },
                new Food { FoodId = 5, FoodName = "Coca Cola", Price = 15000, Description = "Nước ngọt", Image = "coca.jpg", CategoryId = 4, AverageRating = 0, ReviewCount = 0, IsActive = true }
            );

            // ===== FOOD PRICE HISTORIES (5) =====
            modelBuilder.Entity<FoodPriceHistory>().HasData(
                new FoodPriceHistory { FoodPriceHistoryId = 1, FoodId = 1, OldPrice = 40000, NewPrice = 45000, ChangedAt = new DateTime(2025, 1, 10), ChangedBy = 1, Note = "Tăng giá" },
                new FoodPriceHistory { FoodPriceHistoryId = 2, FoodId = 2, OldPrice = 38000, NewPrice = 40000, ChangedAt = new DateTime(2025, 1, 10), ChangedBy = 1, Note = "Điều chỉnh" },
                new FoodPriceHistory { FoodPriceHistoryId = 3, FoodId = 3, OldPrice = 32000, NewPrice = 35000, ChangedAt = new DateTime(2025, 1, 11), ChangedBy = 1, Note = "Tăng giá" },
                new FoodPriceHistory { FoodPriceHistoryId = 4, FoodId = 4, OldPrice = 55000, NewPrice = 60000, ChangedAt = new DateTime(2025, 1, 12), ChangedBy = 1, Note = "Tăng giá" },
                new FoodPriceHistory { FoodPriceHistoryId = 5, FoodId = 5, OldPrice = 12000, NewPrice = 15000, ChangedAt = new DateTime(2025, 1, 12), ChangedBy = 1, Note = "Tăng giá" }
            );

            // ===== FOOD REVIEWS (5) =====
            modelBuilder.Entity<FoodReview>().HasData(
                new FoodReview { FoodReviewId = 1, FoodId = 1, UserId = 2, Rating = 5, Comment = "Ngon", CreatedAt = new DateTime(2025, 1, 6) },
                new FoodReview { FoodReviewId = 2, FoodId = 1, UserId = 3, Rating = 4, Comment = "Ổn", CreatedAt = new DateTime(2025, 1, 7) },
                new FoodReview { FoodReviewId = 3, FoodId = 2, UserId = 4, Rating = 4, Comment = "Tạm", CreatedAt = new DateTime(2025, 1, 8) },
                new FoodReview { FoodReviewId = 4, FoodId = 3, UserId = 5, Rating = 5, Comment = "Rất ngon", CreatedAt = new DateTime(2025, 1, 9) },
                new FoodReview { FoodReviewId = 5, FoodId = 5, UserId = 2, Rating = 4, Comment = "Mát", CreatedAt = new DateTime(2025, 1, 10) }
            );

            // ===== COMBOS (5) =====
            modelBuilder.Entity<Combo>().HasData(
                new Combo { ComboId = 1, ComboName = "Combo Tiết Kiệm", Price = 89000, Description = "Burger + nước", Image = "combo1.jpg", AverageRating = 4.5, ReviewCount = 2, IsActive = true },
                new Combo { ComboId = 2, ComboName = "Combo Gia Đình", Price = 199000, Description = "Cho 4 người", Image = "combo2.jpg", AverageRating = 0, ReviewCount = 0, IsActive = true },
                new Combo { ComboId = 3, ComboName = "Combo Cặp Đôi", Price = 129000, Description = "Cho 2 người", Image = "combo3.jpg", AverageRating = 0, ReviewCount = 0, IsActive = true },
                new Combo { ComboId = 4, ComboName = "Combo Trưa", Price = 99000, Description = "Ăn trưa", Image = "combo4.jpg", AverageRating = 0, ReviewCount = 0, IsActive = true },
                new Combo { ComboId = 5, ComboName = "Combo Snack", Price = 59000, Description = "Ăn nhẹ", Image = "combo5.jpg", AverageRating = 0, ReviewCount = 0, IsActive = true }
            );

            // ===== COMBO DETAILS =====
            modelBuilder.Entity<ComboDetail>().HasData(
                new ComboDetail { ComboId = 1, FoodId = 1, Quantity = 1 },
                new ComboDetail { ComboId = 1, FoodId = 5, Quantity = 1 },
                new ComboDetail { ComboId = 2, FoodId = 1, Quantity = 2 },
                new ComboDetail { ComboId = 3, FoodId = 2, Quantity = 2 },
                new ComboDetail { ComboId = 4, FoodId = 3, Quantity = 2 }
            );

            // ===== COMBO PRICE HISTORIES (5) =====
            modelBuilder.Entity<ComboPriceHistory>().HasData(
                new ComboPriceHistory { ComboPriceHistoryId = 1, ComboId = 1, OldPrice = 85000, NewPrice = 89000, ChangedAt = new DateTime(2025, 1, 10), ChangedBy = 1, Note = "Tăng giá" },
                new ComboPriceHistory { ComboPriceHistoryId = 2, ComboId = 2, OldPrice = 189000, NewPrice = 199000, ChangedAt = new DateTime(2025, 1, 11), ChangedBy = 1, Note = "Điều chỉnh" },
                new ComboPriceHistory { ComboPriceHistoryId = 3, ComboId = 3, OldPrice = 119000, NewPrice = 129000, ChangedAt = new DateTime(2025, 1, 12), ChangedBy = 1, Note = "Tăng giá" },
                new ComboPriceHistory { ComboPriceHistoryId = 4, ComboId = 4, OldPrice = 95000, NewPrice = 99000, ChangedAt = new DateTime(2025, 1, 13), ChangedBy = 1, Note = "Cập nhật" },
                new ComboPriceHistory { ComboPriceHistoryId = 5, ComboId = 5, OldPrice = 55000, NewPrice = 59000, ChangedAt = new DateTime(2025, 1, 14), ChangedBy = 1, Note = "Tăng giá" }
            );

            // ===== COMBO REVIEWS (5) =====
            modelBuilder.Entity<ComboReview>().HasData(
                new ComboReview { ComboReviewId = 1, ComboId = 1, UserId = 2, Rating = 5, Comment = "Rẻ, ngon", CreatedAt = new DateTime(2025, 1, 15) },
                new ComboReview { ComboReviewId = 2, ComboId = 1, UserId = 3, Rating = 4, Comment = "Ổn áp", CreatedAt = new DateTime(2025, 1, 16) },
                new ComboReview { ComboReviewId = 3, ComboId = 2, UserId = 4, Rating = 5, Comment = "Gia đình rất thích", CreatedAt = new DateTime(2025, 1, 17) },
                new ComboReview { ComboReviewId = 4, ComboId = 3, UserId = 5, Rating = 4, Comment = "Khá ngon", CreatedAt = new DateTime(2025, 1, 18) },
                new ComboReview { ComboReviewId = 5, ComboId = 4, UserId = 2, Rating = 4, Comment = "Ăn trưa hợp lý", CreatedAt = new DateTime(2025, 1, 19) }
            );

            // ===== ORDERS (5) =====
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, UserId = 2, OrderDate = new DateTime(2025, 1, 15), TotalAmount = 89000, Status = "Completed" },
                new Order { OrderId = 2, UserId = 3, OrderDate = new DateTime(2025, 1, 16), TotalAmount = 199000, Status = "Pending" },
                new Order { OrderId = 3, UserId = 4, OrderDate = new DateTime(2025, 1, 17), TotalAmount = 129000, Status = "Completed" },
                new Order { OrderId = 4, UserId = 5, OrderDate = new DateTime(2025, 1, 18), TotalAmount = 99000, Status = "Pending" },
                new Order { OrderId = 5, UserId = 2, OrderDate = new DateTime(2025, 1, 19), TotalAmount = 59000, Status = "Completed" }
            );

            // ===== ORDER DETAILS (5) =====
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, FoodId = 1, Quantity = 1, Price = 45000 },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, FoodId = 5, Quantity = 1, Price = 15000 },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, FoodId = 3, Quantity = 2, Price = 35000 },
                new OrderDetail { OrderDetailId = 4, OrderId = 3, FoodId = 2, Quantity = 2, Price = 40000 },
                new OrderDetail { OrderDetailId = 5, OrderId = 4, FoodId = 4, Quantity = 1, Price = 60000 }
            );
        }

    }
}
