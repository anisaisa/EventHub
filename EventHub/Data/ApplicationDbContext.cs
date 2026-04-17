using Microsoft.EntityFrameworkCore;
using EventHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace EventHub.Data
{
    public class ApplicationDbContext : IdentityDbContext <ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Organizer> Organizers { get; set; }

        
       protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Organizer>().HasData(
                new Organizer
                {
                    Id = 1,
                    Name = "Alice",
                    Email = "alice@uni.edu",
                    Department = "CS"
                }
            );

            mb.Entity<Event>().HasData(
                new Event
                {
                    Id = 1,
                    Title = "Hackathon 2026",
                    Date = new DateTime(2026, 5, 15, 0, 0, 0, DateTimeKind.Utc),
                    OrganizerId = 1,
                    Location = "Main Hall",
                    MaxCapacity = 200
                }
            );
        }
    }
}