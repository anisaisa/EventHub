using EventHub.Models;

namespace EventHub.Repositories
{
    public interface IOrganizerRepository
    {
        Task<IEnumerable<Organizer>> GetAllAsync();
        Task AddAsync(Organizer entity);


        Task<Event?> GetByIdAsync(int id);
        Task UpdateAsync(Organizer entity);
        Task DeleteAsync(int id);
        Task<Organizer?> GetOrganizerByIdAsync(int id);
       
    }
}