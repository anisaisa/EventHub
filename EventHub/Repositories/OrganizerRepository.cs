using EventHub.Data;
using EventHub.Models;
using EventHub.Repositories;
using Microsoft.EntityFrameworkCore;

public class OrganizerRepository : IOrganizerRepository
{
    private readonly ApplicationDbContext _context;

    public OrganizerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Organizer>> GetAllAsync()
    {
        return await _context.Organizers.ToListAsync();
    }

    public async Task AddAsync(Organizer entity)
    {
        await _context.Organizers.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<Organizer?> GetByIdAsync(int id)
    {
        return await _context.Organizers.FindAsync(id);
    }

    public async Task UpdateAsync(Organizer entity)
    {
        _context.Organizers.Update(entity);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var entity = _context.Organizers.Find(id);

        if (entity != null)
        {
            _context.Organizers.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }


    public async Task<Organizer?> GetOrganizerByIdAsync(int id)
    {
        return await _context.Organizers.FindAsync(id);
    }

    Task<Event?> IOrganizerRepository.GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }
}