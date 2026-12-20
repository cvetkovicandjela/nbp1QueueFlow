using Microsoft.AspNetCore.Mvc;
using QueueFlow.Model;
using QueueFlow.Services;

namespace QueueFlow.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ApiControllerBase
    {
        public AuthController(AuthService auth) : base(auth)
        {
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Name) ||
                string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Ime, email i lozinka su obavezni.");
            if (req.Password.Length < 6)
                return BadRequest("Lozinka mora imati najmanje 6 karaktera.");
            var user = Auth.CreateUser(req.Name.Trim(), req.Email, req.Password, Roles.User);
            if (user == null)
                return Conflict("Korisnik sa tim email-om vec postoji.");
            return Ok(user.ToPublic());
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Email i lozinka su obavezni.");
            string token = Auth.Login(req.Email, req.Password, out User user);
            if (token == null)
                return Unauthorized("Pogresan email ili lozinka.");

            return Ok(new { token = token, user = user.ToPublic() });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            string token = Auth.GetToken(Request);
            if (token != null)
                Auth.Logout(token);

            return Ok();
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");

            return Ok(user.ToPublic());
        }

        [HttpPut("me")]
        public IActionResult UpdateMe([FromBody] UpdateProfileRequest req)
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");

            if (req == null || string.IsNullOrWhiteSpace(req.Name))
                return BadRequest("Ime je obavezno.");

            Auth.UpdateName(user.Id, req.Name.Trim());
            user.Name = req.Name.Trim();
            return Ok(user.ToPublic());
        }

        [HttpDelete("me")]
        public IActionResult DeleteMe()
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");

            Auth.DeleteUser(user, Auth.GetToken(Request));
            return Ok();
        }
    }
}