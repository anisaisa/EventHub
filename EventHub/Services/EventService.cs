using AutoMapper;
using EventHub.DTOs;
using EventHub.Models;
using EventHub.Repositories;

namespace EventHub.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IOrganizerRepository _organizerRepository;
        private readonly IMapper _mapper;

        public EventService(IEventRepository eventRepository, IOrganizerRepository organizerRepository,IMapper mapper)
         {
            _eventRepository = eventRepository;
          _organizerRepository = organizerRepository;
           _mapper = mapper;
       }

      
      

        
        public async Task<EventDTO> CreateEventAsync(EventCreateDTO dto)  
        {
            //validate title is empty
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentNullException("Event title cannot be empty");

            //validate dte is i  future
            if (dto.Date < DateTime.Now)
                throw new ArgumentException("Event date must be in the future");

            //validate capacity
            if (dto.MaxCapacity <= 0)
                throw new ArgumentException("Max capacity must be positive");

            var entity = _mapper.Map<Event>(dto);
            await _eventRepository.AddAsync(entity);
            return _mapper.Map<EventDTO>(entity);
        }



        public async Task<bool> DeleteEventAsync(int id)
        {
            var entity = await _eventRepository.GetByIdAsync(id);

            if (entity == null)
                return false;

            await _eventRepository.DeleteAsync(id);

            return true;
        }

        public async Task<IEnumerable<EventDTO>> GetAllEventsAsync()
        {
            var events = await _eventRepository.GetAllAsync();
            return _mapper.Map<List<EventDTO>>(events); 
        }

        public async Task<EventDTO?> GetEventByIdAsync(int id)
        {
            var entity = await _eventRepository.GetByIdAsync(id);
            if (entity == null) return null;
            return _mapper.Map<EventDTO>(entity);
        }

        public async Task<IEnumerable<EventDTO>> GetEventsByLocationAsync(string location)
        {
            var allEvents=await _eventRepository.GetAllAsync();
            var loc=allEvents.Where(e=> e.Location == location);

            return _mapper.Map<IEnumerable<EventDTO>>(loc);
        }

        public async Task<IEnumerable<EventDTO>> GetPastEventsAsync()
        {
            var allEvents = await _eventRepository.GetAllAsync();

            var pastEvents=allEvents
                .Where(e => e.Date < DateTime.Now)
                .OrderBy(e => e.Date)
                .ToList();

            return _mapper.Map<IEnumerable<EventDTO>>(pastEvents);
        }
        public async Task<int> CountAllEventsAsync()
        {
            var allEvents = await _eventRepository.GetAllAsync();
            return allEvents.Count();
        }

        public async Task<IEnumerable<EventDTO>> GetUpcomingEventsAsync(int days)
        {
            

            var allEvents = await _eventRepository.GetAllAsync();

            var upcomingEvents = allEvents
                .Where(e => e.Date > DateTime.Now &&
                            e.Date < DateTime.Now.AddDays(days))
                .OrderBy(e => e.Date);

            return _mapper.Map<IEnumerable<EventDTO>>(upcomingEvents);
        }
        


        public async Task<EventDTO?> UpdateEventAsync(int id,EventCreateDTO updatedEvent)
        {

            //validate title is empty
            if (string.IsNullOrWhiteSpace(updatedEvent.Title))
                throw new ArgumentNullException("Event title cannot be empty");

            //validate dte is in future
            if (updatedEvent.Date < DateTime.Now)
                throw new ArgumentException("Event date must be in the future");

            //validate capacity
            if (updatedEvent.MaxCapacity <= 0)
                throw new ArgumentException("Max capacity must be positive");

            var existing = await _eventRepository.GetByIdAsync(id);
            if (existing == null) return null;
            _mapper.Map(updatedEvent, existing);
            await _eventRepository.UpdateAsync(existing);
            return _mapper.Map<EventDTO>(existing);

           
        }

        public async Task<Event> GetLargestEventAsync()
        {
            var allEvents=await _eventRepository.GetAllAsync();
            return allEvents.OrderByDescending(e => e.Date).First();

        }

        public async Task<bool> IsLocationAvailableAsync(string location, DateTime date)
        {
            var allEvents = await _eventRepository.GetAllAsync();

            return !allEvents.Any(e =>
                e.Location == location &&
                e.Date.Date == date.Date
            );
        }


        public async Task<IEnumerable<Event>> GetEventsByOrganizerAsync(int organizerId)
        {
            var allEvents = await _eventRepository.GetAllAsync();

            return allEvents
                .Where(e => e.OrganizerId == organizerId)
                .ToList();
        

    }

        public async Task AssignOrganizerToEventAsync(int eventId, int organizerId)
        {
            // 1. Get event
            var eventEntity = await _eventRepository.GetByIdAsync(eventId);
            if (eventEntity == null)
                throw new KeyNotFoundException("Event not found");

            // 2. Get organizer
            var organizer = await _organizerRepository.GetByIdAsync(organizerId);
            if (organizer == null)
                throw new KeyNotFoundException("Organizer not found");

            // 3. Assign organizer
            eventEntity.OrganizerId = organizer.Id;

            // 4. Save changes
            await _eventRepository.UpdateAsync(eventEntity);
        }
    }
}

