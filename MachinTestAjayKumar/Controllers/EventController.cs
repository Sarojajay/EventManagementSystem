using MachinTestAjayKumar.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MachinTestAjayKumar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly MachinTestContext _context;
        public EventController(MachinTestContext context)
        {
                _context= context;
        }
        [HttpGet("GetAllEvents")]
        public async Task<IActionResult> GetEvent()
        {
            var events = await _context.Eventts.ToListAsync();

            var tickets = await _context.Tickets.ToListAsync();

            var result = events.Select(e => new {
                id = e.Id,
                eventName = e.EventName,
                organizer = e.Organizer,
                startDate = e.StartDate,
                endDate = e.EndDate,
                descriptions = e.Descriptions,
                tickets = tickets.Where(t => t.EventId == e.Id).Select(t => new {
                    id = t.Id,
                    ticketNo = t.TicketNo,
                    price = t.Price
                }).ToList()
            }).ToList();

            if (result.Count == 0)
            {
                return NotFound("No Data Found");
            }

            return Ok(result);
        }

        [HttpGet("GetEventById/{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var eventData = await _context.Eventts.FirstOrDefaultAsync(x => x.Id == id);

            if (eventData == null)
            {
                return NotFound("Event not found");
            }

            var tickets = await _context.Tickets.Where(t => t.EventId == id).ToListAsync();

            
            var result = new
            {
                id = eventData.Id,
                eventName = eventData.EventName,
                organizer = eventData.Organizer,
                startDate = eventData.StartDate,
                endDate = eventData.EndDate,
                descriptions = eventData.Descriptions,
                tickets = tickets.Select(t => new {
                    id = t.Id,
                    ticketNo = t.TicketNo,
                    price = t.Price
                }).ToList()
            };

            return Ok(result);
        }
        [HttpPost("SaveEvent")]
        public async Task<IActionResult> SaveEvent([FromBody] EventDTO dto)
        {
            var newEvent = new Eventt
            {
                EventName = dto.EventName,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Descriptions = dto.EventDescription,
                Organizer = dto.Organizer
            };

            _context.Eventts.Add(newEvent);
            await _context.SaveChangesAsync();

            if (dto.Tickets != null && dto.Tickets.Count > 0)
            {
                var ticketEntities = dto.Tickets.Select(t => new Ticket
                {
                    TicketNo = t.TicketNo,
                    Price = t.Price,
                    EventId = newEvent.Id
                }).ToList();

                _context.Tickets.AddRange(ticketEntities);
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Event and Tickets saved successfully" });
        }

        [HttpDelete("DeleteTicket/{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == id);

            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }

            try
            {
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Ticket deleted successfully",
                    deletedId = id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error: " + ex.Message });
            }
        }

        [HttpPut("UpdateTicket")]
        public async Task<IActionResult> UpdateTicket([FromBody] TicketUpdateDTO dto)
        {
            var ticket = await _context.Tickets.FindAsync(dto.Id);

            if (ticket == null)
            {
                return NotFound("ticket not found");
            }
            ticket.TicketNo = dto.TicketNo;
            ticket.Price = dto.Price;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return Ok(new {
                message = "Ticket update success" ,
                data=ticket
            });
        }
    }
}
