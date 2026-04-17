using EventHub.DTOs;
using AutoMapper;
using EventHub.Models;
namespace EventHub.Profiles
{
    public class EventProfile : Profile
    {
        public EventProfile()
        {
            CreateMap<Event, EventDTO>();
            CreateMap<EventCreateDTO,Event>();
            CreateMap<Event, EventDTO>()
                .ForMember(
                dest => dest.OrganizerName,
                opt => opt.MapFrom(src => src.Organizer != null
                ? src.Organizer.Name : ""));
        }
    }
}
