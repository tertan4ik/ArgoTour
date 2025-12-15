using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArgoTour.Wpf.Services;

public class EmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Employee>> GetAllAsync() =>
        _db.Employees.OrderBy(e => e.FullName).ToListAsync();

    public async Task AddAsync(Employee employee)
    {
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _db.Employees.Update(employee);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Employee employee)
    {
        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();
    }
}
