using EventHub.DTOs;
using EventHub.Models;
using EventHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    //GET ALL
    [HttpGet]
    
    public async Task<IActionResult> GetAll()
    {
        var events = await _eventService.GetAllEventsAsync();
        return Ok(events);
    }

    // GET BY ID (FIXED ROUTE)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var eventEntity = await _eventService.GetEventByIdAsync(id);

        if (eventEntity == null)
            return NotFound();

        return Ok(eventEntity);
    }

    // CREATE (use DTO ideally, but keeping your model if required)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EventCreateDTO ev)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _eventService.CreateEventAsync(ev);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    //  uPDATE (FIXED ModelState)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EventCreateDTO updatedEvent)
    {
        try
        {
            if (!ModelState.IsValid) //FIXED
                return BadRequest(ModelState);

            var updated = await _eventService.UpdateEventAsync(id, updatedEvent);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    //DELETE
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _eventService.DeleteEventAsync(id);

        if (!success)
            return NotFound();

        return NoContent();
    }

    //UPCOMING EVENTS
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming([FromQuery] int days = 7)
    {
        var events = await _eventService.GetUpcomingEventsAsync(days);

        if (events == null)
            return NotFound();

        return Ok(events);
    }

    // PAST EVENTS (MOVED INSIDE CLASS)
    [HttpGet("past")]
    public async Task<IActionResult> GetPast()
    {
        var past = await _eventService.GetPastEventsAsync();

        if (past == null)
            return NotFound();

        return Ok(past);
    }

    //EVENTS BY LOCATION
    [HttpGet("by-location")]
    public async Task<IActionResult> GetLocation([FromQuery] string location)
    {
        var locations = await _eventService.GetEventsByLocationAsync(location);

        if (locations == null)
            return NotFound();

        return Ok(locations);
    }
}