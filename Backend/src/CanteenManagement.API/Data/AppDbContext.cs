using CanteenManagement.API.Helpers;
using CanteenManagement.API.Models.Auth;
using CanteenManagement.API.Models.Categories;
using CanteenManagement.API.Models.Common;
using CanteenManagement.API.Models.Feedback;
using CanteenManagement.API.Models.Inventory;
using CanteenManagement.API.Models.Menu;
using CanteenManagement.API.Models.Orders;
using CanteenManagement.API.Models.Outlets;
using CanteenManagement.API.Models.Settings;
using Microsoft.EntityFrameworkCore;

namespace CanteenManagement.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<CanteenOutlet> CanteenOutlets => Set<CanteenOutlet>();
        public DbSet<CanteenOutletSetting> CanteenOutletSettings => Set<CanteenOutletSetting>();
        public DbSet<CanteenStaffAssignment> CanteenStaffAssignments => Set<CanteenStaffAssignment>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<MenuItemVariant> MenuItemVariants => Set<MenuItemVariant>();
        public DbSet<MenuItemAddon> MenuItemAddons => Set<MenuItemAddon>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OrderTimeline> OrderTimelines => Set<OrderTimeline>();
        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
        public DbSet<CanteenWarehouse> CanteenWarehouses => Set<CanteenWarehouse>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();
        public DbSet<StockRequest> StockRequests => Set<StockRequest>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<FeedbackTicket> FeedbackTickets => Set<FeedbackTicket>();
        public DbSet<FeedbackHistory> FeedbackHistories => Set<FeedbackHistory>();
        public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => new { u.CampusId, u.Username }).IsUnique();
                entity.HasIndex(u => new { u.CampusId, u.Email }).IsUnique();
                entity.Property(u => u.Role).HasDefaultValue("Student");
                entity.Property(u => u.IsActive).HasDefaultValue(true);
            });

            // CanteenOutlet configuration
            modelBuilder.Entity<CanteenOutlet>(entity =>
            {
                entity.HasIndex(o => new { o.CampusId, o.Code }).IsUnique();
                entity.HasOne(o => o.Settings)
                      .WithOne(s => s.Outlet)
                      .HasForeignKey<CanteenOutletSetting>(s => s.OutletId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Category configuration
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => new { c.CampusId, c.Name }).IsUnique();
            });

            // MenuItem configuration
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasIndex(m => new { m.CampusId, m.Code }).IsUnique();
                entity.HasOne(m => m.Outlet)
                      .WithMany()
                      .HasForeignKey(m => m.OutletId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m => m.Category)
                      .WithMany(c => c.MenuItems)
                      .HasForeignKey(m => m.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Order configuration
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasIndex(o => o.Token);
                entity.HasIndex(o => o.Status);
                entity.HasIndex(o => o.OrderDate);
            });

            // InventoryItem configuration
            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.HasIndex(i => new { i.OutletId, i.IngredientName });
            });

            // CanteenStaffAssignment configuration
            modelBuilder.Entity<CanteenStaffAssignment>(entity =>
            {
                entity.HasIndex(a => a.UserId);
                entity.HasIndex(a => a.OutletId);
                entity.HasOne(a => a.Outlet)
                      .WithMany()
                      .HasForeignKey(a => a.OutletId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // CanteenWarehouse configuration
            modelBuilder.Entity<CanteenWarehouse>(entity =>
            {
                entity.HasIndex(w => new { w.CampusId, w.Code }).IsUnique();
            });

            // Notification configuration
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasIndex(n => n.CampusId);
                entity.HasIndex(n => n.UserId);
                entity.HasIndex(n => n.TargetRole);
                entity.HasIndex(n => n.OutletId);
                entity.HasIndex(n => n.IsRead);
                entity.HasIndex(n => n.CreatedAt);
            });
        }
    }
}
