using Microsoft.Extensions.Primitives;

namespace EventHub.DTOs
{
    public class OrganizerDTO
    {
        public int id { get; set;  }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Department {  get; set;}

        public int EventCount { get; set; }



    }
}
