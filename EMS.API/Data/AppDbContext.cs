using EMS.API.Models;
using Microsoft.EntityFrameworkCore;
namespace EMS.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor http) : DbContext(options)
{
    public string Workspace => http.HttpContext?.User.FindFirst("workspace")?.Value ?? "none";
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AppUser> Users => Set<AppUser>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>().HasIndex(u=>u.Username).IsUnique();
        var e=b.Entity<Employee>();
        e.HasIndex(x=>new {x.Workspace,x.Email}).IsUnique();
        e.HasQueryFilter(x=>x.Workspace==Workspace);
        e.Property(x=>x.Salary).HasConversion(v=>(long)(v*100),v=>v/100m);
    }
}
