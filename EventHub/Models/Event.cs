using System.ComponentModel.DataAnnotations;

namespace EventHub.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Title { get; set; }
        public string? Description { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required, StringLength(200)]
        public string Location { get; set; }

        [Range(1, 5000)]
        public int MaxCapacity { get; set; }

        //FK: must match an existing Organizer.id
        public int OrganizerId { get; set; }
        public Organizer? Organizer { get; set; }
    }
}
