using EntitiesLayer.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;


namespace DataAccesLayer
{
    public partial class Database : DbContext
    {
        public Database()
            : base("name=DatabaseRPP")
        {
        }

        public virtual DbSet<Catalog> Catalogs { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<OrderStatu> OrderStatus { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Warehouse> Warehouses { get; set; }
        public virtual DbSet<WarehouseItem> WarehouseItems { get; set; }
        public virtual DbSet<Wine> Wines { get; set; }
        public virtual DbSet<Winery> Wineries { get; set; }
        public virtual DbSet<Region> Regions { get; set; }

        public virtual DbSet<Customer> Customers { get; set; }

        public virtual DbSet<DeliveryNote> DeliveryNotes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Catalog>()
                .HasMany(e => e.Wines)
                .WithMany(e => e.Catalogs)
                .Map(m => m.ToTable("CatalogItem").MapLeftKey("Id_WineCatalog").MapRightKey("Id_Wine"));

            modelBuilder.Entity<Order>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Order)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderStatu>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<OrderStatu>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OrderStatu>()
                .HasMany(e => e.Orders)
                .WithRequired(e => e.OrderStatu)
                .HasForeignKey(e => e.OrderStatus_ID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<User>()
                .HasMany(e => e.Orders)
                .WithRequired(e => e.User)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Warehouse>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Warehouse>()
                .Property(e => e.Adress)
                .IsUnicode(false);

            modelBuilder.Entity<Warehouse>()
                .HasMany(e => e.WarehouseItems)
                .WithRequired(e => e.Warehouse)
                .HasForeignKey(e => e.Warehouse_ID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Wine>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Wine>()
                .Property(e => e.Sort)
                .IsUnicode(false);

            modelBuilder.Entity<Wine>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Wine)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Wine>()
                .HasMany(e => e.WarehouseItems)
                .WithRequired(e => e.Wine)
                .HasForeignKey(e => e.Wine_ID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.FirstName)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.LastName)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.OIB)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.Username)
                .IsUnicode(false);

            modelBuilder.Entity<Customer>()
                .Property(e => e.Password)
                .IsUnicode(false);
        }
    }
}
