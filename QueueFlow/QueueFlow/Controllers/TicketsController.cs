using Microsoft.AspNetCore.Mvc;
using QueueFlow.Model;
using QueueFlow.Services;

namespace QueueFlow.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketsController : ApiControllerBase
    {
        private readonly ServiceRepository _services;
        private readonly TicketRepository _tickets;

        public TicketsController(AuthService auth, ServiceRepository services, TicketRepository tickets) : base(auth)
        {
            _services = services;
            _tickets = tickets;
        }

        // korisnik preuzima tiket za izabranu uslugu
        [HttpPost]
        public IActionResult Create([FromBody] CreateTicketRequest req)
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");
            if (req == null || string.IsNullOrEmpty(req.ServiceId))
                return BadRequest("ID usluge je obavezan.");
            var service = _services.GetById(req.ServiceId);
            if (service == null)
                return NotFound("Usluga ne postoji.");
            if (!service.IsActive)
                return BadRequest("Usluga trenutno nije aktivna.");

            if (_tickets.GetActiveTicket(user.Id, service.Id) != null)
                return Conflict("Vec imate aktivan tiket za ovu uslugu.");
            var ticket = _tickets.Create(user.Id, service);
            return Ok(_tickets.GetInfo(ticket));
        }

        // istorija tiketa ulogovanog korisnika
        [HttpGet("my")]
        public IActionResult GetMyTickets()
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");
            var result = _tickets.GetUserTickets(user.Id).Select(t => _tickets.GetInfo(t)).ToList();
            return Ok(result);
        }

        // pozicija i status jednog tiketa
        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");
            var ticket = _tickets.GetById(id);
            if (ticket == null)
                return NotFound("Tiket ne postoji.");
            if (ticket.UserId != user.Id && user.Role != Roles.Admin)
                return StatusCode(403, "Ovo nije vas tiket.");

            return Ok(_tickets.GetInfo(ticket));
        }

        // otkazivanje tiketa (status prelazi u cancelled)
        [HttpDelete("{id}")]
        public IActionResult Cancel(string id)
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");
            var ticket = _tickets.GetById(id);
            if (ticket == null)
                return NotFound("Tiket ne postoji.");

            if (ticket.UserId != user.Id)
                return StatusCode(403, "Ovo nije vas tiket.");

            if (ticket.Status != TicketStatus.Waiting)
                return BadRequest("Mogu se otkazati samo tiketi koji cekaju.");

            _tickets.Cancel(ticket);
            ticket.Status = TicketStatus.Cancelled;
            return Ok(_tickets.GetInfo(ticket));
        }
    }
}