using Microsoft.AspNetCore.Mvc;
using QueueFlow.Model;
using QueueFlow.Services;

namespace QueueFlow.Controllers
{
    [ApiController]
    [Route("api/services")]
    public class ServicesController : ApiControllerBase
    {
        private readonly ServiceRepository _services;

        public ServicesController(AuthService auth, ServiceRepository services) : base(auth)
        {
            _services = services;
        }
        private object ToInfo(Service s)
        {
            return new
            {
                s.Id,
                s.Name,
                s.Description,
                s.AvgMinutes,
                s.IsActive,
                s.CurrentCode,
                waitingCount = _services.GetWaitingCount(s.Id)
            };
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _services.GetAll().Select(s => ToInfo(s)).ToList();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var service = _services.GetById(id);
            if (service == null)
                return NotFound("Usluga ne postoji.");

            return Ok(ToInfo(service));
        }

        [HttpPost]
        public IActionResult Create([FromBody] ServiceRequest req)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;

            if (req == null || string.IsNullOrWhiteSpace(req.Name))
                return BadRequest("Naziv usluge je obavezan.");

            var service = new Service
            {
                Name = req.Name.Trim(),
                Description = req.Description,
                AvgMinutes = req.AvgMinutes > 0 ? req.AvgMinutes : 5,
                IsActive = req.IsActive
            };

            return Ok(ToInfo(_services.Create(service)));
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] ServiceRequest req)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;

            if (req == null || string.IsNullOrWhiteSpace(req.Name))
                return BadRequest("Naziv usluge je obavezan.");
            var service = _services.Update(id, req);
            if (service == null)
                return NotFound("Usluga ne postoji.");
            return Ok(ToInfo(service));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var denied = CheckAdmin();
            if (denied != null) return denied;
            var service = _services.GetById(id);
            if (service == null)
                return NotFound("Usluga ne postoji.");
            if (_services.GetWaitingCount(id) > 0)
                return Conflict("Usluga se ne moze obrisati dok u redu ima korisnika koji cekaju.");

            _services.Delete(id);
            return Ok();
        }
    }
}