using Microsoft.EntityFrameworkCore;
using MauiApp2.Models;

namespace MauiApp2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public string DbPath { get; }

        public ApplicationDbContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, "employee_management.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка отношений между Company и Department
            modelBuilder.Entity<Company>()
                .HasMany(c => c.Departments)
                .WithOne(d => d.Company)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка отношений между Department и Employee
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(e => e.Department)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public override int SaveChanges()
        {
            // Автоматическая генерация идентификаторов и названий
            foreach (var entry in ChangeTracker.Entries<Department>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DepartmentId = Departments.Count();
                    entry.Entity.DepartmentName = $"Отдел{entry.Entity.DepartmentId}";
                }
            }

            foreach (var entry in ChangeTracker.Entries<Employee>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.EmployeeId = Employees.Count();
                    entry.Entity.EmployeeName = $"Сотрудник{entry.Entity.EmployeeId + 1}";
                }
            }
            return base.SaveChanges();
        }
    }
}
