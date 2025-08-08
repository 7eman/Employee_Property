using EmployeePropertySystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace EmployeePropertySystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeProperty> EmployeeProperties { get; set; }
        public DbSet<EmployeePropertyOption> EmployeePropertyOptions { get; set; }
        public DbSet<EmployeePropertyValue> EmployeePropertyValues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeProperty>()
                .HasMany(p => p.Options)
                .WithOne(o => o.Property)
                .HasForeignKey(o => o.PropertyId);

            modelBuilder.Entity<EmployeePropertyValue>()
                .HasOne(v => v.Property)
                .WithMany()
                .HasForeignKey(v => v.PropertyId);
        }
    }
}
