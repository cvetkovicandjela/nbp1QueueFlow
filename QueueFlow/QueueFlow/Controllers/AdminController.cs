using Microsoft.AspNetCore.Mvc;
using QueueFlow.Model;
using QueueFlow.Services;

namespace QueueFlow.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ApiControllerBase
    {
        private readonly ServiceRepository _services;
        private readonly TicketRepository _tickets;

        public AdminController(AuthService auth, ServiceRepository services, TicketRepository tickets) : base(auth)
        {
            _services = services;
            _tickets = tickets;
        }

        // aktivni redovi
        [HttpGet("queues")]
        public IActionResult GetQueues()
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;
            var result = _services.GetAll().Select(s => new
            {
                s.Id,
                s.Name,
                s.IsActive,
                s.CurrentCode,
                waitingCount = _services.GetWaitingCount(s.Id)
            }).ToList();
            return Ok(result);
        }

        // korisnici koji cekaju u jednom redu
        [HttpGet("queues/{serviceId}")]
        public IActionResult GetQueue(string serviceId)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;
            var service = _services.GetById(serviceId);
            if (service == null)
                return NotFound("Usluga ne postoji.");

            return Ok(new
            {
                service = service,
                waiting = _tickets.GetWaitingList(serviceId)
            });
        }

        // "Pozovi sledeceg"
        [HttpPost("queues/{serviceId}/next")]
        public IActionResult CallNext(string serviceId)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;

            var service = _services.GetById(serviceId);
            if (service == null)
                return NotFound("Usluga ne postoji.");

            if (!string.IsNullOrEmpty(service.CurrentTicketId))
                return Conflict("Prvo oznacite trenutnog korisnika kao usluzenog ili ga preskocite.");

            var ticket = _tickets.CallNext(serviceId);
            if (ticket == null)
                return NotFound("Red je prazan.");

            return Ok(_tickets.GetInfo(ticket));
        }

        // korisnik je usluzen
        [HttpPost("tickets/{id}/complete")]
        public IActionResult Complete(string id)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;

            var ticket = _tickets.GetById(id);
            if (ticket == null)
                return NotFound("Tiket ne postoji.");
            if (ticket.Status != TicketStatus.Called)
                return BadRequest("Tiket nije pozvan.");
            _tickets.Complete(ticket);
            ticket.Status = TicketStatus.Completed;
            return Ok(_tickets.GetInfo(ticket));
        }

        // korisnik se nije pojavio
        [HttpPost("tickets/{id}/skip")]
        public IActionResult Skip(string id)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;
            var ticket = _tickets.GetById(id);
            if (ticket == null)
                return NotFound("Tiket ne postoji.");
            if (ticket.Status != TicketStatus.Called)
                return BadRequest("Tiket nije pozvan.");

            _tickets.Skip(ticket);
            ticket.Status = TicketStatus.Skipped;
            return Ok(_tickets.GetInfo(ticket));
        }

        // promena prioriteta (0 = obican, 1 = prioritetan)
        [HttpPut("tickets/{id}/priority")]
        public IActionResult SetPriority(string id, [FromBody] PriorityRequest req)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;

            if (req == null || (req.Priority != 0 && req.Priority != 1))
                return BadRequest("Prioritet mora biti 0 ili 1.");

            var ticket = _tickets.GetById(id);
            if (ticket == null)
                return NotFound("Tiket ne postoji.");
            if (ticket.Status != TicketStatus.Waiting)
                return BadRequest("Prioritet se moze menjati samo tiketima koji cekaju.");
            _tickets.SetPriority(ticket, req.Priority);
            return Ok(_tickets.GetInfo(ticket));
        }

        // zavrseni, otkazani i preskoceni tiketi
        [HttpGet("history")]
        public IActionResult GetHistory([FromQuery] int count = 50)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;

            if (count < 1 || count > 200)
                count = 50;

            return Ok(_tickets.GetHistory(count));
        }
    }
}