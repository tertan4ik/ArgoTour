using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArgoTour.Wpf.Services;

public class BookingService
{
    private readonly AppDbContext _db;
    public BookingService(AppDbContext db) => _db = db;

    public Task<List<Booking>> GetAllAsync() => _db.Bookings.OrderByDescending(b => b.BookingDate).ToListAsync();

    public Task<List<Tour>> GetToursAsync() => _db.Tours.OrderBy(t => t.StartDate).ToListAsync();
    public Task<List<Hotel>> GetHotelsAsync() => _db.Hotels.OrderBy(h => h.Name).ToListAsync();
    public Task<List<Room>> GetRoomsByHotelAsync(int hotelId) => _db.Rooms.Where(r => r.HotelId == hotelId).OrderBy(r => r.RoomNumber).ToListAsync();
    public Task<List<Client>> GetClientsAsync() => _db.Clients.OrderBy(c => c.FullName).ToListAsync();
    public Task<List<Employee>> GetEmployeesAsync() => _db.Employees.OrderBy(e => e.FullName).ToListAsync();

    public async Task AddAsync(Booking booking)
    {
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        _db.Bookings.Update(booking);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync();
    }
}
