using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArgoTour.Wpf.Services;

public class RoomService
{
    private readonly AppDbContext _db;
    public RoomService(AppDbContext db) => _db = db;

    public Task<List<Room>> GetAllAsync() => _db.Rooms.OrderBy(r => r.HotelId).ThenBy(r => r.RoomNumber).ToListAsync();
    public Task<List<Hotel>> GetHotelsAsync() => _db.Hotels.OrderBy(h => h.Name).ToListAsync();

    public async Task AddAsync(Room room)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Room room)
    {
        _db.Rooms.Update(room);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Room room)
    {
        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();
    }
}
