using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace APIDemo.Models;

public partial class KaniniTrainingDbContext : DbContext
{
    public KaniniTrainingDbContext()
    {
    }

    public KaniniTrainingDbContext(DbContextOptions<KaniniTrainingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

   

    

    public virtual DbSet<Product> Products { get; set; }

   



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=LAPTOP-R68LUJKV\\SQLEXPRESS;initial catalog=KaniniTrainingDb;integrated security=true;trustservercertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        

       

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProId);

            entity.HasIndex(e => e.CatId, "IX_Products_catId");

            entity.Property(e => e.ProId).HasColumnName("proId");
            entity.Property(e => e.CatId).HasColumnName("catId");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price");
            entity.Property(e => e.ProName).HasColumnName("proName");

            entity.HasOne(d => d.Cat).WithMany(p => p.Products).HasForeignKey(d => d.CatId);
        });

       

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
