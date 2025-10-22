using Microsoft.EntityFrameworkCore;

namespace MultiMart2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for all your entities
        public DbSet<Model.User> Users { get; set; }

        public DbSet<Model.Category> Category { get; set; }
        public DbSet<Model.Payment> Payment { get; set; }
        public DbSet<Model.Review> Review { get; set; }

        public DbSet<Model.Product> Products { get; set; }
        public DbSet<Model.Orders> Orders { get; set; }
        public DbSet<Model.OrderItem> OrderItems { get; set; }
        public DbSet<Model.DeliveryAgent> DeliveryAgents { get; set; }
        public DbSet<Model.CartItem> CartItems { get; set; }

        public DbSet<Model.OrderStatus> OrderStatuses { get; set; } // <-- Add this line

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Explicitly map tables if you want to control table names
            modelBuilder.Entity<Model.User>().ToTable("Users");

            modelBuilder.Entity<Model.Product>().ToTable("Products");
            modelBuilder.Entity<Model.Orders>().ToTable("Orders");
            modelBuilder.Entity<Model.OrderItem>().ToTable("OrderItems");
            modelBuilder.Entity<Model.DeliveryAgent>().ToTable("DeliveryAgents");
            modelBuilder.Entity<Model.OrderStatus>().ToTable("OrderStatuses"); // <-- Add this line
            modelBuilder.Entity<Model.CartItem>().ToTable("CartItems");
            modelBuilder.Entity<Model.Payment>().ToTable("Payment");
            modelBuilder.Entity<Model.Review>().ToTable("Review");
            modelBuilder.Entity<Model.Category>().ToTable("Category");

            // Add relationships, constraints, etc. if needed
        }

    }
}
