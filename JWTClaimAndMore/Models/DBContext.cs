using JWTClaimAndMore.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Roles)
            .WithMany(r => r.Users)
            .UsingEntity<Dictionary<string, object>>(
                "UserRoles", // table name
                j => j.HasOne<Role>().WithMany().HasForeignKey("RoleId"),
                j => j.HasOne<User>().WithMany().HasForeignKey("UserId")
            )
            .HasData(
        new { UserId = 1, RoleId = 1 }, // abcperson → Admin
        new { UserId = 1, RoleId = 3 }, // abcperson → User
        new { UserId = 2, RoleId = 2 }  // xyzperson → Manager
    ); ;



        modelBuilder.Entity<User>()
            .HasMany(u => u.Departments)
            .WithMany(d => d.Users)
            .UsingEntity<Dictionary<string, object>>(
                "UserDepartments",
                j => j.HasOne<Department>().WithMany().HasForeignKey("DepartmentId"),
                j => j.HasOne<User>().WithMany().HasForeignKey("UserId")
            ).HasData(
                new { UserId = 1, DepartmentId = 1 },
                new { UserId = 2, DepartmentId = 2 }
            );

        modelBuilder.Entity<Role>().HasData(
           new Role { RoleId = 1, RoleName = "Admin" },
           new Role { RoleId = 2, RoleName = "Manager" },
           new Role { RoleId = 3, RoleName = "User" }
       );

        modelBuilder.Entity<Department>().HasData(
             new Department { DepartmentId = 1, DepartmentName = "IT" },
             new Department { DepartmentId = 2, DepartmentName = "HR" },
             new Department { DepartmentId = 3, DepartmentName = "Finance" }
         );

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "abcperson", PasswordHash = "password123" },
            new User { UserId = 2, Username = "xyzperson", PasswordHash = "password456" }
            );

    }
}
