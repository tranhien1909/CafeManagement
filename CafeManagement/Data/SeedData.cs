using CafeManagement.Models;
using CafeManagement.Services;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new CafeDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<CafeDbContext>>());

            // Seed Users
            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@cafe.com",
                    PasswordHash = AuthService.HashPassword("admin123"),
                    Role = "Admin",
                    FullName = "Administrator",
                    Phone = "0123456789",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                context.Users.Add(admin);

                var staff1 = new User
                {
                    Username = "staff1",
                    Email = "staff1@cafe.com",
                    PasswordHash = AuthService.HashPassword("staff123"),
                    Role = "Staff",
                    FullName = "Staff Member 1",
                    Phone = "0987654321",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                context.Users.Add(staff1);

                var staff2 = new User
                {
                    Username = "staff2",
                    Email = "staff2@cafe.com",
                    PasswordHash = AuthService.HashPassword("staff123"),
                    Role = "Staff",
                    FullName = "Staff Member 2",
                    Phone = "0912345678",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                context.Users.Add(staff2);

                context.SaveChanges();
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Coffee", Description = "Specialty coffee varieties", DisplayOrder = 1, IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Tea", Description = "Various tea types", DisplayOrder = 2, IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Juice", Description = "Fresh fruit juices", DisplayOrder = 3, IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Smoothie", Description = "Smoothie varieties", DisplayOrder = 4, IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Dessert", Description = "Cakes and desserts", DisplayOrder = 5, IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Snacks", Description = "Snacks and light meals", DisplayOrder = 6, IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Main Dishes", Description = "Rice, noodles, and main courses", DisplayOrder = 7, IsActive = true, CreatedAt = DateTime.Now }
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            // Seed Menu Items
            if (!context.MenuItems.Any())
            {
                var coffeeCategory = context.Categories.First(c => c.Name == "Coffee");
                var teaCategory = context.Categories.First(c => c.Name == "Tea");
                var juiceCategory = context.Categories.First(c => c.Name == "Juice");
                var smoothieCategory = context.Categories.First(c => c.Name == "Smoothie");
                var dessertCategory = context.Categories.First(c => c.Name == "Dessert");
                var snackCategory = context.Categories.First(c => c.Name == "Snacks");
                var mainCategory = context.Categories.First(c => c.Name == "Main Dishes");

                var menuItems = new List<MenuItem>
                {
                    // Coffee
                    new MenuItem { Name = "Black Coffee", Description = "Rich and bold black coffee", Price = 25000, Type = "Drink", CategoryId = coffeeCategory.Id, IsAvailable = true, StockQuantity = 100, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Coffee with Milk", Description = "Creamy coffee with condensed milk", Price = 30000, Type = "Drink", CategoryId = coffeeCategory.Id, IsAvailable = true, StockQuantity = 100, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Cappuccino", Description = "Italian cappuccino", Price = 55000, Type = "Drink", CategoryId = coffeeCategory.Id, IsAvailable = true, StockQuantity = 50, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Latte", Description = "Delicious latte", Price = 60000, Type = "Drink", CategoryId = coffeeCategory.Id, IsAvailable = true, StockQuantity = 50, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Espresso", Description = "Strong espresso", Price = 40000, Type = "Drink", CategoryId = coffeeCategory.Id, IsAvailable = true, StockQuantity = 50, Unit = "Cup", CreatedAt = DateTime.Now },
                    
                    // Tea
                    new MenuItem { Name = "Peach Tea", Description = "Refreshing peach tea", Price = 35000, Type = "Drink", CategoryId = teaCategory.Id, IsAvailable = true, StockQuantity = 80, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Lemon Tea", Description = "Fresh lemon tea", Price = 30000, Type = "Drink", CategoryId = teaCategory.Id, IsAvailable = true, StockQuantity = 80, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Milk Tea", Description = "Delicious milk tea", Price = 40000, Type = "Drink", CategoryId = teaCategory.Id, IsAvailable = true, StockQuantity = 80, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Green Tea", Description = "Pure green tea", Price = 25000, Type = "Drink", CategoryId = teaCategory.Id, IsAvailable = true, StockQuantity = 80, Unit = "Cup", CreatedAt = DateTime.Now },
                    
                    // Juice
                    new MenuItem { Name = "Orange Juice", Description = "Fresh orange juice", Price = 45000, Type = "Drink", CategoryId = juiceCategory.Id, IsAvailable = true, StockQuantity = 60, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Watermelon Juice", Description = "Cool watermelon juice", Price = 40000, Type = "Drink", CategoryId = juiceCategory.Id, IsAvailable = true, StockQuantity = 60, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Apple Juice", Description = "Fresh apple juice", Price = 45000, Type = "Drink", CategoryId = juiceCategory.Id, IsAvailable = true, StockQuantity = 60, Unit = "Cup", CreatedAt = DateTime.Now },
                    
                    // Smoothie
                    new MenuItem { Name = "Strawberry Smoothie", Description = "Strawberry smoothie", Price = 50000, Type = "Drink", CategoryId = smoothieCategory.Id, IsAvailable = true, StockQuantity = 50, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Mango Smoothie", Description = "Delicious mango smoothie", Price = 50000, Type = "Drink", CategoryId = smoothieCategory.Id, IsAvailable = true, StockQuantity = 50, Unit = "Cup", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Avocado Smoothie", Description = "Creamy avocado smoothie", Price = 55000, Type = "Drink", CategoryId = smoothieCategory.Id, IsAvailable = true, StockQuantity = 50, Unit = "Cup", CreatedAt = DateTime.Now },
                    
                    // Dessert
                    new MenuItem { Name = "Flan", Description = "Caramel flan", Price = 35000, Type = "Dessert", CategoryId = dessertCategory.Id, IsAvailable = true, StockQuantity = 30, Unit = "Piece", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Tiramisu", Description = "Italian tiramisu", Price = 65000, Type = "Dessert", CategoryId = dessertCategory.Id, IsAvailable = true, StockQuantity = 20, Unit = "Piece", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Cheesecake", Description = "New York cheesecake", Price = 70000, Type = "Dessert", CategoryId = dessertCategory.Id, IsAvailable = true, StockQuantity = 20, Unit = "Piece", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Chocolate Cake", Description = "Dark chocolate cake", Price = 60000, Type = "Dessert", CategoryId = dessertCategory.Id, IsAvailable = true, StockQuantity = 25, Unit = "Piece", CreatedAt = DateTime.Now },
                    
                    // Snacks
                    new MenuItem { Name = "French Fries", Description = "Crispy french fries", Price = 45000, Type = "Snack", CategoryId = snackCategory.Id, IsAvailable = true, StockQuantity = 40, Unit = "Portion", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Sandwich", Description = "Mixed sandwich", Price = 55000, Type = "Snack", CategoryId = snackCategory.Id, IsAvailable = true, StockQuantity = 30, Unit = "Piece", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Salad", Description = "Fresh vegetable salad", Price = 60000, Type = "Snack", CategoryId = snackCategory.Id, IsAvailable = true, StockQuantity = 25, Unit = "Portion", CreatedAt = DateTime.Now },
                    
                    // Main dishes
                    new MenuItem { Name = "Chicken Rice", Description = "Grilled chicken with rice", Price = 75000, Type = "Food", CategoryId = mainCategory.Id, IsAvailable = true, StockQuantity = 20, Unit = "Portion", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Beef Pho", Description = "Traditional beef pho", Price = 80000, Type = "Food", CategoryId = mainCategory.Id, IsAvailable = true, StockQuantity = 20, Unit = "Bowl", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Hue Beef Noodle", Description = "Hue style beef noodle", Price = 75000, Type = "Food", CategoryId = mainCategory.Id, IsAvailable = true, StockQuantity = 20, Unit = "Bowl", CreatedAt = DateTime.Now },
                    new MenuItem { Name = "Stir-fried Noodles", Description = "Seafood stir-fried noodles", Price = 85000, Type = "Food", CategoryId = mainCategory.Id, IsAvailable = true, StockQuantity = 20, Unit = "Portion", CreatedAt = DateTime.Now }
                };
                context.MenuItems.AddRange(menuItems);
                context.SaveChanges();
            }

            // Seed Tables
            if (!context.Tables.Any())
            {
                var tables = new List<Table>();
                for (int i = 1; i <= 20; i++)
                {
                    tables.Add(new Table
                    {
                        TableNumber = $"T{i:D2}",
                        Status = "Available",
                        Capacity = i <= 10 ? 4 : (i <= 15 ? 6 : 8),
                        Location = i <= 5 ? "Inside" : (i <= 10 ? "Outside" : (i <= 15 ? "VIP" : "Private")),
                        CreatedAt = DateTime.Now
                    });
                }
                context.Tables.AddRange(tables);
                context.SaveChanges();
            }
        }
    }
}

