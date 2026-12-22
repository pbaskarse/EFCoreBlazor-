using EFCoreBlazor.Data;
using EFCoreBlazor.Model;
using Microsoft.EntityFrameworkCore;
namespace EFCoreBlazor.Services;

public class DepartmentService
{
    
     private readonly AppDbContext _context;
    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Department>> GetAllAsync()
    {
        return await _context.Department.ToListAsync();
    }

    public async Task AddAsync(Department department)
    {
        _context.Department.Add(department);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Department department)
    {
        var existingDepartment = await _context.Department.FindAsync(department.Id);
        if (existingDepartment != null)
        {
            existingDepartment.Deptid = department.Deptid;
            await _context.SaveChangesAsync();
        }
    }
    public async Task DeleteAsync(int id)
    {
        var department = await _context.Department.FindAsync(id);
        if (department != null)
        {
            _context.Department.Remove(department);
            await _context.SaveChangesAsync();
        }
       
    }

}