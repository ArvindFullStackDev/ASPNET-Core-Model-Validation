using Microsoft.EntityFrameworkCore;
using ModelsValidation.Configurations;

namespace ModelsValidation.Models
{
    public class ModelContext : DbContext
    {
        public ModelContext(DbContextOptions<ModelContext> options)
          : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One to Many Entit Frame Work ReleationShip
            modelBuilder.Entity<Employee>()
                .HasOne(d => d.Department)
                .WithMany(e => e.Employees)
                .HasForeignKey(e => e.DepartmentId);

            // modelBuilder.Entity<Employee>().Property(x => x.Name).IsRequired();
            // modelBuilder.Entity<Employee>().Property(x => x.Name).HasMaxLength(50);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.Property(x => x.Name).IsRequired().HasMaxLength(50);
                // Add Another property you want                 
            });
            modelBuilder.ApplyConfiguration(new DepartmentConfig());

        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    //This loads all config classes automatically.
        //    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ModelContext).Assembly);
        //}

    }
}
