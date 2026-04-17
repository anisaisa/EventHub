using Microsoft.AspNetCore.Identity;

namespace EventHub.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; } 

    }
}