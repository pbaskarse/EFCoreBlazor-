using Microsoft.EntityFrameworkCore;
using BlazorApp1.Model;

namespace BlazorApp1.Data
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