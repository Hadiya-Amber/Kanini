using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Services.Helpers;

namespace OnlinePharmacyPortal.Infrastructure.Data.Seed
{
    public static class DbInitializer
    {
        public static void Seed(PharmacyDbContext context)
        {
            context.Database.EnsureCreated();

            // --- Admin User ---
            if (!context.Users.Any(u => u.Role == UserRole.Admin))
            {
                context.Users.Add(new User
                {
                    Name = "Admin",
                    Email = "admin@pharmacy.com",
                    PasswordHash = PasswordHasher.Hash("Admin@123"), // pre-hashed
                    Role = UserRole.Admin,
                    CreatedDate = DateTime.UtcNow
                });
            }

            // --- Medicines (dynamic expiry dates) ---
            if (!context.Medicines.Any())
            {
                var medicines = new List<Medicine>
                {
                    new Medicine { Name = "Aloe Vera Gel", Price = 250m, ExpiryDate = DateTime.UtcNow.AddYears(2), Description = "Soothing gel for skin", CategoryId = 1, CreatedDate = DateTime.UtcNow, IsDeleted = false },
                    new Medicine { Name = "Vitamin C 500mg", Price = 120m, ExpiryDate = DateTime.UtcNow.AddYears(2), Description = "Immunity booster", CategoryId = 2, CreatedDate = DateTime.UtcNow, IsDeleted = false },
                    new Medicine { Name = "Paracetamol 500mg", Price = 40m, ExpiryDate = DateTime.UtcNow.AddYears(1), Description = "Pain & fever relief", CategoryId = 3, CreatedDate = DateTime.UtcNow, IsDeleted = false }
                };
                context.Medicines.AddRange(medicines);
            }

            // --- Optional AuditLog ---
            if (!context.AuditLogs.Any())
            {
                context.AuditLogs.Add(new AuditLog
                {
                    TableName = "Seed",
                    Action = "InitialSeed",
                    OldValues = null,
                    NewValues = "Categories, Medicines, Users",
                    ChangedBy = "System",
                    CreatedDate = DateTime.UtcNow,
                    IsDeleted = false
                });
            }

            context.SaveChanges();
        }
    }
}
