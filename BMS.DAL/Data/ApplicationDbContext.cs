using Microsoft.EntityFrameworkCore;
using BMS.DAL.Models;

namespace BMS.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<EmployeeAccount> EmployeeAccounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<EmployeeTask> EmployeeTasks { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
    .Property(o => o.TotalAmount)
    .HasPrecision(18, 2);


            modelBuilder.Entity<Order>()
    .HasOne(o => o.Customer)
    .WithMany()
    .HasForeignKey(o => o.CustomerId)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmployeeAccount>()
    .HasOne(ea => ea.Employee)
    .WithOne()
    .HasForeignKey<EmployeeAccount>(ea => ea.EmployeeId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeAccount>()
                .HasIndex(ea => ea.Email)
                .IsUnique();

            modelBuilder.Entity<CustomerAccount>()
    .HasOne(ca => ca.Customer)
    .WithOne()
    .HasForeignKey<CustomerAccount>(ca => ca.CustomerId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerAccount>()
                .HasIndex(ca => ca.Email)
                .IsUnique();
        }

    }

}
