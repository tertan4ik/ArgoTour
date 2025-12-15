using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArgoTour.Wpf.Services;

public class TourService
{
    private readonly AppDbContext _db;

    public TourService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Tour>> GetAllAsync() =>
        _db.Tours.OrderBy(t => t.StartDate).ToListAsync();

    public async Task AddAsync(Tour tour)
    {
        _db.Tours.Add(tour);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tour tour)
    {
        _db.Tours.Update(tour);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Tour tour)
    {
        _db.Tours.Remove(tour);
        await _db.SaveChangesAsync();
    }
}
