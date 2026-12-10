using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<EmployeeExperience> EmployeeExperiences => Set<EmployeeExperience>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<State> States => Set<State>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<PincodeMaster> Pincodes => Set<PincodeMaster>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
    public DbSet<InAppNotification> InAppNotifications => Set<InAppNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Employee ----
        modelBuilder.Entity<Employee>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();

            e.HasOne(x => x.Department)
             .WithMany(d => d.Employees)
             .HasForeignKey(x => x.DepartmentId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.City)
             .WithMany()
             .HasForeignKey(x => x.CityId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Employee 1 -> * Experiences ----
        modelBuilder.Entity<EmployeeExperience>(e =>
        {
            e.HasOne(x => x.Employee)
             .WithMany(emp => emp.Experiences)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Department>().HasIndex(x => x.Name).IsUnique();

        // ---- Location masters ----
        modelBuilder.Entity<PincodeMaster>(p =>
        {
            p.HasIndex(x => x.Code);
            p.HasIndex(x => new { x.Code, x.CityId }).IsUnique();
        });

        // ---- Notification log: enums stored as text ----
        modelBuilder.Entity<NotificationLog>(n =>
        {
            n.Property(x => x.EventType).HasConversion<string>().HasMaxLength(30);
            n.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        });

        SeedData(modelBuilder);
    }

    
    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Human Resources" },
            new Department { Id = 2, Name = "Information Technology" },
            new Department { Id = 3, Name = "Finance" },
            new Department { Id = 4, Name = "Sales" },
            new Department { Id = 5, Name = "Marketing" },
            new Department { Id = 6, Name = "Operations" });

        modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "India" });

        modelBuilder.Entity<State>().HasData(
            new State { Id = 1, Name = "Maharashtra", CountryId = 1 },
            new State { Id = 2, Name = "Gujarat", CountryId = 1 },
            new State { Id = 3, Name = "Karnataka", CountryId = 1 },
            new State { Id = 4, Name = "Delhi", CountryId = 1 },
            new State { Id = 5, Name = "Tamil Nadu", CountryId = 1 });

        modelBuilder.Entity<City>().HasData(
            new City { Id = 1, Name = "Mumbai", StateId = 1 },
            new City { Id = 2, Name = "Thane", StateId = 1 },
            new City { Id = 3, Name = "Pune", StateId = 1 },
            new City { Id = 4, Name = "Palghar", StateId = 1 },
            new City { Id = 5, Name = "Navi Mumbai", StateId = 1 },
            new City { Id = 6, Name = "Ahmedabad", StateId = 2 },
            new City { Id = 7, Name = "Surat", StateId = 2 },
            new City { Id = 8, Name = "Bengaluru", StateId = 3 },
            new City { Id = 9, Name = "Mysuru", StateId = 3 },
            new City { Id = 10, Name = "New Delhi", StateId = 4 },
            new City { Id = 11, Name = "Chennai", StateId = 5 });

        modelBuilder.Entity<PincodeMaster>().HasData(
            new PincodeMaster { Id = 1, Code = "400001", CityId = 1 },
            new PincodeMaster { Id = 2, Code = "400601", CityId = 2 },
            new PincodeMaster { Id = 3, Code = "411001", CityId = 3 },
            new PincodeMaster { Id = 4, Code = "401404", CityId = 4 },
            new PincodeMaster { Id = 5, Code = "400703", CityId = 5 },
            new PincodeMaster { Id = 6, Code = "400703", CityId = 1 },
            new PincodeMaster { Id = 7, Code = "380001", CityId = 6 },
            new PincodeMaster { Id = 8, Code = "395003", CityId = 7 },
            new PincodeMaster { Id = 9, Code = "560001", CityId = 8 },
            new PincodeMaster { Id = 10, Code = "570001", CityId = 9 },
            new PincodeMaster { Id = 11, Code = "110001", CityId = 10 },
            new PincodeMaster { Id = 12, Code = "600001", CityId = 11 });
    }
}