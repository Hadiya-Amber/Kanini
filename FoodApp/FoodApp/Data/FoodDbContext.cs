using FoodApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.Data
{
    public class FoodDbContext:DbContext
    {
        public FoodDbContext(DbContextOptions<FoodDbContext> options):base(options) 
        { 
        
        }
        public DbSet<FoodApp.Models.Food> Foods { get; set; }
        public DbSet<FoodApp.Models.Orders> Orders { get; set; }
        public DbSet<FoodApp.Models.CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Food>().HasData(
                new Food { FoodId = 1, Name = "Pasta", price = 300, category = "Italian", imageurl = "Images/pasta.jpg" },
                new Food { FoodId = 2, Name = "Biriyani", price = 500, category = "Hyderabadi", imageurl = "Images/bir.jpeg" },
                new Food { FoodId = 3, Name = "Meals", price = 150, category = "Indian", imageurl = "Images/sou.jpeg" }
                );
        }
    }
}
