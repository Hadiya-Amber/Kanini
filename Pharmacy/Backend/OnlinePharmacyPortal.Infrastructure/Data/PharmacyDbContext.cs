using Microsoft.EntityFrameworkCore;
using OnlinePharmacyPortal.Core.Entities;
using System.Text.Json;

namespace OnlinePharmacyPortal.Infrastructure.Data
{
    public class PharmacyDbContext : DbContext
    {
        public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

        // DbSets
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Medicine> Medicines => Set<Medicine>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PharmacyDbContext).Assembly);

            base.OnModelCreating(modelBuilder);

            // Seed initial data
            Seed.DataSeeder.Seed(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var auditEntries = new List<AuditLog>();

            // 1️⃣ Detect changes
            foreach (var entry in ChangeTracker.Entries()
                         .Where(e => e.State != EntityState.Unchanged))
            {
                if (entry.Entity is AuditLog) continue; // skip AuditLogs themselves

                var audit = new AuditLog
                {
                    TableName = entry.Entity.GetType().Name,
                    CreatedDate = now,
                    ChangedBy = "admin@pharmacy.com", // TODO: replace with current logged-in user
                    Action = entry.State.ToString(),
                    OldValues = (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                        ? JsonSerializer.Serialize(entry.OriginalValues.ToObject())
                        : null,
                    NewValues = (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                        ? JsonSerializer.Serialize(entry.CurrentValues.ToObject())
                        : null
                };

                auditEntries.Add(audit);
            }

            // 2️⃣ Save main changes first
            var result = await base.SaveChangesAsync(cancellationToken);

            // 3️⃣ Add all audit logs in the same transaction
            if (auditEntries.Any())
            {
                AuditLogs.AddRange(auditEntries);
                await base.SaveChangesAsync(cancellationToken); // save audits
            }

            return result;
        }
    }
}
