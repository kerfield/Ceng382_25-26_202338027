using CareBite.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CareBite.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<CustomizationGroup> CustomizationGroups { get; set; }
        public DbSet<CustomizationOption> CustomizationOptions { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderItemCustomizationOption> OrderItemCustomizationOptions { get; set; }

        public DbSet<Rating> Ratings { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MenuItem>()
                .HasOne(m => m.Caretaker)
                .WithMany()
                .HasForeignKey(m => m.CaretakerId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<CustomizationGroup>()
                .HasOne(g => g.MenuItem)
                .WithMany(m => m.CustomizationGroups)
                .HasForeignKey(g => g.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CustomizationOption>()
                .HasOne(o => o.CustomizationGroup)
                .WithMany(g => g.CustomizationOptions)
                .HasForeignKey(o => o.CustomizationGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany()
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<OrderItemCustomizationOption>()
                .HasOne(o => o.OrderItem)
                .WithMany(oi => oi.SelectedOptions)
                .HasForeignKey(o => o.OrderItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Rating>()
                .HasOne(r => r.Caretaker)
                .WithMany()
                .HasForeignKey(r => r.CaretakerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Rating>()
                .HasOne(r => r.Order)
                .WithMany()
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Rating>()
                .HasOne(r => r.OrderItem)
                .WithMany()
                .HasForeignKey(r => r.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Rating>()
                .HasOne(r => r.MenuItem)
                .WithMany()
                .HasForeignKey(r => r.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}