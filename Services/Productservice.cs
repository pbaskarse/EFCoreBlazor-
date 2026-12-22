using EFCoreBlazor.Model;
using EFCoreBlazor.Data;
using Microsoft.EntityFrameworkCore;

namespace EFCoreBlazor.Services;

public class ProductService
{
     private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Wireless Mouse", Price = 25.99m },
        new Product { Id = 2, Name = "Mechanical Keyboard", Price = 79.50m }
    };

    public List<Product> GetAll() => _products;

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }


    public void Add(Product product)
    {
        product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(new Product { Id = product.Id, Name = product.Name, Price = product.Price });
    }
public async Task AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Product product)
    {
        var existingProduct = await _context.Products.FindAsync(product.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            await _context.SaveChangesAsync();
        }
    }
    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
    public void Update(Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existing != null)
        {
            existing.Name = product.Name;
            existing.Price = product.Price;
        }
    }

    public void Delete(int id)
    {
        var product = _products.FirstOrDefault(p=>p.Id == id);
        if (product != null)
        {
            _products.Remove(product);
        }
    }
}
