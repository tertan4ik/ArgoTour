using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArgoTour.Wpf.Services;

public class HotelService
{
    private readonly AppDbContext _db;

    public HotelService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Hotel>> GetAllAsync() =>
        _db.Hotels.ToListAsync();

    public async Task AddAsync(Hotel hotel)
    {
        _db.Hotels.Add(hotel);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Hotel hotel)
    {
        _db.Hotels.Update(hotel);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Hotel hotel)
    {
        _db.Hotels.Remove(hotel);
        await _db.SaveChangesAsync();
    }
}
