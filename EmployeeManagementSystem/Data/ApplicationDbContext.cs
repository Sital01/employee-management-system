using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeType> EmployeeTypes { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Transfer> Transfers { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<ItemRequest> ItemRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table names
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<EmployeeType>().ToTable("EmployeeTypes");
            modelBuilder.Entity<Vendor>().ToTable("Vendors");
            modelBuilder.Entity<Item>().ToTable("Items");
            modelBuilder.Entity<Transfer>().ToTable("Transfers");
            modelBuilder.Entity<Stock>().ToTable("Stocks");
            modelBuilder.Entity<ItemRequest>().ToTable("ItemRequests");

            // Decimal precision
            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Item>()
                .Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            // Soft delete query filters
            modelBuilder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<EmployeeType>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Vendor>().HasQueryFilter(v => !v.IsDeleted);
            modelBuilder.Entity<Item>().HasQueryFilter(i => !i.IsDeleted);

            // Relationships
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.EmployeeType)
                .WithMany(et => et.Employees)
                .HasForeignKey(e => e.EmployeeTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Item>()
                .HasOne(i => i.Vendor)
                .WithMany(v => v.Items)
                .HasForeignKey(i => i.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transfer>()
                .HasOne(t => t.Employee)
                .WithMany(e => e.Transfers)
                .HasForeignKey(t => t.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transfer>()
                .HasOne(t => t.Item)
                .WithMany(i => i.Transfers)
                .HasForeignKey(t => t.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Item)
                .WithOne(i => i.Stock)
                .HasForeignKey<Stock>(s => s.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ItemRequest>()
                .HasOne(ir => ir.Employee)
                .WithMany(e => e.ItemRequests)
                .HasForeignKey(ir => ir.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ItemRequest>()
                .HasOne(ir => ir.Item)
                .WithMany(i => i.ItemRequests)
                .HasForeignKey(ir => ir.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            modelBuilder.Entity<Employee>().HasIndex(e => e.Email);
            modelBuilder.Entity<Vendor>().HasIndex(v => v.VendorName);
            modelBuilder.Entity<Item>().HasIndex(i => i.ItemName);
        }
    }
}
