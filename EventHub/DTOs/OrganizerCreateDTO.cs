using System.ComponentModel.DataAnnotations;

namespace EventHub.DTOs
{
    public class OrganizerCreateDTO
    {

        [Required,StringLength(100)]
        public string Name { get; set; }

        [Required,EmailAddress]
        public string Email { get; set; }

        [StringLength(100)]
        public string Department { get; set; }
    }
}
