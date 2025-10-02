using Microsoft.EntityFrameworkCore;
using InventoryDB.Domain;
using System;

namespace InventoryDB.DAL.EF
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext() { }

        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ReceiptStatus> ReceiptStatuses { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptItem> ReceiptItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connStr =
                    System.Configuration.ConfigurationManager
                        .ConnectionStrings["InventoryDB"].ConnectionString;

                optionsBuilder.UseSqlServer(connStr);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === Category ===
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.CategoryName).HasColumnName("category_name");

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });

            // === Product ===
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.ProductId)
                      .HasColumnName("product_id")
                      .ValueGeneratedOnAdd();   // 👈 додай це!

                entity.Property(e => e.ProductName).HasColumnName("product_name");
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.DateAdded).HasColumnName("date_added");

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)  
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);


                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });

            // === User ===
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
                entity.Property(e => e.RoleId).HasColumnName("role_id");

                entity.HasOne(u => u.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });

            // === Role ===
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(e => e.RoleId);
                entity.Property(e => e.RoleId).HasColumnName("role_id");
                entity.Property(e => e.RoleName).HasColumnName("role_name");

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });

            // === Supplier ===
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Suppliers");
                entity.HasKey(e => e.SupplierId);
                entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
                entity.Property(e => e.SupplierName).HasColumnName("supplier_name");
                entity.Property(e => e.ContactPerson).HasColumnName("contact_person");
                entity.Property(e => e.Phone).HasColumnName("phone");
                entity.Property(e => e.Address).HasColumnName("address");

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });

            // === ReceiptStatus ===
            modelBuilder.Entity<ReceiptStatus>(entity =>
            {
                entity.ToTable("ReceiptStatuses");
                entity.HasKey(e => e.StatusId);
                entity.Property(e => e.StatusId).HasColumnName("status_id");
                entity.Property(e => e.StatusName).HasColumnName("status_name");

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });

            // === Receipt ===
            modelBuilder.Entity<Receipt>(entity =>
            {
                entity.ToTable("Receipts");
                entity.HasKey(e => e.ReceiptId);

                entity.Property(e => e.ReceiptId)
                      .HasColumnName("receipt_id")
                      .ValueGeneratedOnAdd();   // 👈 обов’язково автоінкремент

                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
                entity.Property(e => e.StatusId).HasColumnName("status_id");
                entity.Property(e => e.ReceiptDate).HasColumnName("receipt_date");

                // FK до Users
                entity.HasOne(r => r.User)
                      .WithMany(u => u.Receipts)
                      .HasForeignKey(r => r.UserId)  // 👈 явний ForeignKey
                      .OnDelete(DeleteBehavior.Restrict);

                // FK до Suppliers
                entity.HasOne(r => r.Supplier)
                      .WithMany(s => s.Receipts)     // 👈 якщо ти додаси ICollection<Receipt> у Supplier
                      .HasForeignKey(r => r.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                // FK до ReceiptStatuses
                entity.HasOne(r => r.Status)
                      .WithMany(s => s.Receipts)     // 👈 якщо ти додаси ICollection<Receipt> у ReceiptStatus
                      .HasForeignKey(r => r.StatusId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });
            // === ReceiptItem ===
            modelBuilder.Entity<ReceiptItem>(entity =>
            {
                entity.ToTable("ReceiptItems");
                entity.HasKey(e => e.ReceiptItemId);

                entity.Property(e => e.ReceiptItemId).HasColumnName("receipt_item_id");
                entity.Property(e => e.ReceiptId).HasColumnName("receipt_id");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.HasOne(ri => ri.Product)
                      .WithMany(p => p.ReceiptItems)   // 👈 тільки цей
                      .HasForeignKey(ri => ri.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ri => ri.Receipt)
                      .WithMany(r => r.Items)
                      .HasForeignKey(ri => ri.ReceiptId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.RowInsertTime)
                      .HasColumnName("RowInsertTime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RowUpdateTime)
                      .HasColumnName("RowUpdateTime")
                      .IsRequired(false);
            });
        }
    }
}