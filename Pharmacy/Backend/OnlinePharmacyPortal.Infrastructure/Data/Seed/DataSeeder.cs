using Microsoft.EntityFrameworkCore;
using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Infrastructure.Data.Seed
{
    public static class DataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)   // ✅ method name MUST match
        {
            var fixedDate = new DateTime(2025, 9, 20);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Skincare", Description = "Creams, lotions, acne care", ImageUrl = null, CreatedDate = fixedDate, IsDeleted = false },
                new Category { Id = 2, Name = "Vitamins", Description = "Vitamins & supplements", ImageUrl = null, CreatedDate = fixedDate, IsDeleted = false },
                new Category { Id = 3, Name = "Pain Relief", Description = "Pain relief tablets & gels", ImageUrl = null, CreatedDate = fixedDate, IsDeleted = false }
            );
        }
    }
}
