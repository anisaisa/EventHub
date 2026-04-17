using EventHub.DTOs;
using EventHub.Models;

namespace EventHub.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventDTO>> GetAllEventsAsync();
        Task<EventDTO> CreateEventAsync(EventCreateDTO dto);


        Task<EventDTO?> GetEventByIdAsync(int id);
        Task <EventDTO>UpdateEventAsync(int id,EventCreateDTO updatedEvent);
        Task <bool>DeleteEventAsync(int id);

        Task<IEnumerable<EventDTO>> GetUpcomingEventsAsync(int days);
        Task<IEnumerable<EventDTO>>GetEventsByLocationAsync(string location);
        Task<IEnumerable<EventDTO>> GetPastEventsAsync();
        Task<int> CountAllEventsAsync();
        Task<Event>GetLargestEventAsync();
        Task<bool> IsLocationAvailableAsync(string location, DateTime date);
        Task<IEnumerable<Event>> GetEventsByOrganizerAsync(int organizerId);
        Task AssignOrganizerToEventAsync(int eventId, int organizerId);
    }
}
