using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Models
{
    public class AppDbContext :DbContext 
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
       public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasKey(u => u.Username);
                e.Property(u => u.Username).HasColumnName("username").HasMaxLength(200);
                e.Property(u => u.Password).HasColumnName("password").IsRequired().HasMaxLength(200);
                e.Property(u => u.FullName).HasColumnName("fullName").IsRequired().HasMaxLength(200);
                e.Property(u => u.DateOfBirth).HasColumnName("dateOfBirth").HasColumnType("date").IsRequired();
            });
            modelBuilder.Entity<Customer>(e =>
            {
                e.ToTable("Customers");
                e.HasKey(c => c.CustomerId);
                e.Property(c => c.CustomerId).HasColumnName("customerId");
                e.Property(c => c.CustomerName).HasColumnName("customerName").IsRequired().HasMaxLength(200);
                e.Property(c => c.Location).HasColumnName("location").IsRequired().HasMaxLength(200);
                e.Property(c => c.Contact).HasColumnName("contact").IsRequired();
                e.Property(c => c.Username).HasColumnName("username").IsRequired().HasMaxLength(200);

                // Config Foreign Key
                e.HasOne(c => c.User)
                 .WithMany(u => u.Customers)
                 .HasForeignKey(c => c.Username)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
