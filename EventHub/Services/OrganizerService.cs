using AutoMapper;
using EventHub.DTOs;
using EventHub.Models;
using EventHub.Repositories;

namespace EventHub.Services
{
    public class OrganizerService : IOrganizerService
    {
        private readonly IOrganizerRepository _organizerRepository;
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public OrganizerService(IOrganizerRepository organizerRepository, IEventRepository eventRepository,IMapper mapper)
        {
            _organizerRepository = organizerRepository;
            _eventRepository = eventRepository;
            _mapper = mapper;
        }

        
        public async Task<IEnumerable<OrganizerDTO>> GetAllOrganizersAsync()
        {
            var organizers= await _organizerRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<OrganizerDTO>>(organizers);
        }

        public async Task<OrganizerDTO?> GetOrganizerByIdAsync(int id)
        {
            var organizer = await _organizerRepository.GetOrganizerByIdAsync(id);

            if (organizer == null)
                return null;

            return _mapper.Map<OrganizerDTO>(organizer);
        }

        public async Task<OrganizerDTO> CreateOrganizerAsync(OrganizerCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                 throw new ArgumentException("organizer name cannot be empty");

            if (dto.Name.Length < 2)
                throw new ArgumentException("name must be at least 2 characters");

            //map dto  to entity
            var entity= _mapper.Map<Organizer>(dto);
            //save to database
            await _organizerRepository.AddAsync(entity);
            //return dto
            return _mapper.Map<OrganizerDTO>(entity);


        }

        public async Task<OrganizerDTO?> UpdateOrganizerAsync(int id, OrganizerCreateDTO dto)
        {
            
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name cannot be empty");

            if (dto.Name.Length < 2)
                throw new ArgumentException("Name must be at least 2 characters");

            
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email cannot be empty");

            // Get existing organizer
            var existingOrg = await _organizerRepository.GetOrganizerByIdAsync(id);
            if (existingOrg == null)
                return null;

            

            // Map new values into existing entity
            _mapper.Map(dto, existingOrg);

            //Update database
            await _organizerRepository.UpdateAsync(existingOrg);

           
            return _mapper.Map<OrganizerDTO>(existingOrg);
        }

        public async Task<bool> DeleteOrganizerAsync(int id)
        {
            var existing = await _organizerRepository.GetOrganizerByIdAsync(id);
            if(existing == null)
                return false;

           await _organizerRepository.DeleteAsync(id);

            return true;
        }

        public async Task<int> GetOrganizerCountAsync()
        {
            var org= await _organizerRepository.GetAllAsync();
            return org.Count();
        }
        


        public async Task<IEnumerable<OrganizerDTO>> GetOrganizersWithUpcomingEventsAsync()
        {


            //get all org
            var organizer= await _organizerRepository.GetAllAsync();
            
            //get all events
            var events= await _eventRepository.GetAllAsync();

            //duhet filter

            var result = organizer.Where(o =>
            events.Any(e =>
            e.OrganizerId == o.Id &&
            e.Date > DateTime.Now));

            return _mapper.Map<IEnumerable<OrganizerDTO>>(result);
        }

        public async Task<IEnumerable<OrganizerDTO>> GetOrganizersByEmailDomainAsync(string domain)
        {

            if (domain == null)
                throw new ArgumentNullException("domain cannot be null");

            var organizer = await _organizerRepository.GetAllAsync();


            var result = organizer.Where(o =>
            o.Email.EndsWith(domain, StringComparison.OrdinalIgnoreCase)).ToList();

            return _mapper.Map<IEnumerable<OrganizerDTO>>(result);
        }
        public async Task<IEnumerable<OrganizerDTO>> GetOrganizersSortedByNameAsync()
        {
            var organizers = await _organizerRepository.GetAllAsync();

            var sorted = organizers.OrderBy(o => o.Name);

            return _mapper.Map<IEnumerable<OrganizerDTO>>(sorted);
        }

        public async Task<Dictionary<string, int>> GetOrganizerCountByDepartmentAsync()
        {
            var organizer = await _organizerRepository.GetAllAsync();

            return organizer.GroupBy(o =>
            o.Department).ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<IEnumerable<OrganizerDTO>> GetOrganizersWithoutEventsAsync()
        {
            var organizers = await _organizerRepository.GetAllAsync();
            var events = await _eventRepository.GetAllAsync();

            var result = organizers.Where(o =>
                !events.Any(e => e.OrganizerId == o.Id));

            return _mapper.Map<IEnumerable<OrganizerDTO>>(result);
        }

        public async Task<IEnumerable<OrganizerDTO>> GetOrganizersWithEventsAsync()
        {
            var organizer= await _organizerRepository.GetAllAsync();
            var events= await _eventRepository.GetAllAsync();
            var result= organizer.Where(o =>
            events.Any(e => e.OrganizerId == o.Id)).ToList();

            return _mapper.Map<IEnumerable<OrganizerDTO>>(result);
        }

        public async Task<OrganizerDTO> GetTopOrganizerAsync()
        {
            var organizer= await _organizerRepository.GetAllAsync();
            var events= await _eventRepository.GetAllAsync();

            var topOrganizer = organizer.OrderByDescending(o => events.Count(e => e.OrganizerId == o.Id))
                .FirstOrDefault();

            if (topOrganizer == null)
                throw new KeyNotFoundException("there is not any organizer");

            return _mapper.Map<OrganizerDTO>(topOrganizer);
        }

        public async Task<IEnumerable<OrganizerDTO>> GetOrganizersByEventLocationAsync(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException("Location cannot be empty");


            var organizer=await _organizerRepository.GetAllAsync();
            var events=await _eventRepository.GetAllAsync();

            var result= organizer
        .Where(o => events.Any(e =>
            e.OrganizerId == o.Id &&
            e.Location.Equals(location, StringComparison.OrdinalIgnoreCase)))
        .ToList();

            return _mapper.Map<IEnumerable<OrganizerDTO>>(result);

        }

        public async Task<bool> DeleteOrganizerIfNoEventsAsync(int organizerId)
        {
            //Get organizer by ID
            var organizer = await _organizerRepository.GetByIdAsync(organizerId);

            if (organizer == null)
                return false;

            // Get all events
            var events = await _eventRepository.GetAllAsync();

            //Check if organizer has events
            if (events.Any(e => e.OrganizerId == organizerId))
                throw new InvalidOperationException("Cannot delete organizer with existing events");

            //Delete organizer
            await _organizerRepository.DeleteAsync(organizerId);

            return true;
        }
    }

    }

