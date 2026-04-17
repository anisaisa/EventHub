using EventHub.DTOs;
using EventHub.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizerController : ControllerBase
    {
        private readonly IOrganizerService _organizerService;

        public OrganizerController(IOrganizerService organizerService)
        {
            _organizerService = organizerService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllOrganizers()
        {
            var organizer = await _organizerService.GetAllOrganizersAsync();
            return Ok(organizer);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrganizerById(int id)
        {
            var organizer = await _organizerService.GetOrganizerByIdAsync(id);
            if (organizer == null)
                return NotFound();

            return Ok(organizer);

        }

        [HttpPost]
        public async Task<IActionResult> CreateOrganizer([FromBody] OrganizerCreateDTO org)
        {
            //validate input
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var organizer = await _organizerService.CreateOrganizerAsync(org);


            return CreatedAtAction(
                nameof(GetOrganizerById),
                new { id = organizer.id },
                organizer
            );
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateOrganizer(int id, [FromBody] OrganizerCreateDTO org)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var organizer = await _organizerService.UpdateOrganizerAsync(id, org);

            if (organizer == null)
                return NotFound();

            return Ok(organizer);

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            
        var organizer = await _organizerService.DeleteOrganizerAsync(id);

            if(!organizer)
                return NotFound();

            return NoContent();


        }
        [HttpGet("count")]

        public async Task<IActionResult>Count()
        {
            var organizer=await _organizerService.GetOrganizerCountAsync();

            return Ok(organizer);
        }

        [HttpGet("upcoming")]

        public async Task<IActionResult>Getupcoming()
        {
            var organizer=await _organizerService.GetOrganizersWithUpcomingEventsAsync();

    return Ok(organizer);
        }


        [HttpDelete("delete-if-no-events/{id}")]
        public async Task<IActionResult> DeleteIfNoEvents(int id)
        {
            try
            {
                var deleted = await _organizerService.DeleteOrganizerIfNoEventsAsync(id);

                if (!deleted)
                    return NotFound("Organizer not found");

                return NoContent(); 
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
