using Microsoft.EntityFrameworkCore;
using EFCoreBlazor.Model;

namespace EFCoreBlazor.Data
{
public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Department> Department => Set<Department>();
}
}