using AutoMapper;
using EventHub.Models;
using EventHub.DTOs;

namespace EventHub.Profiles
{
    public class OrganizerProfile : Profile
    {
        public OrganizerProfile()
        {
           
            CreateMap<Organizer, OrganizerDTO>();

            CreateMap<OrganizerCreateDTO, Organizer>();
        }
    }
}