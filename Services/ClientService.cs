using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArgoTour.Wpf.Services;

public class ClientService
{
    private readonly AppDbContext _db;
    public ClientService(AppDbContext db) => _db = db;

    public Task<List<Client>> GetAllAsync() => _db.Clients.OrderBy(c => c.FullName).ToListAsync();

    public async Task AddAsync(Client client)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Client client)
    {
        _db.Clients.Update(client);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Client client)
    {
        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
    }
}
