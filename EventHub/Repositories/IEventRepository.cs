using EventHub.Models;

namespace EventHub.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task AddAsync(Event entity);

       
        Task<Event?> GetByIdAsync(int id);
        Task UpdateAsync(Event entity);
        Task DeleteAsync(int id);
        //Task GetByIdAsync();
    }
}