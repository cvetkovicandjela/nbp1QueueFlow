using Microsoft.AspNetCore.Mvc;
using QueueFlow.Model;
using QueueFlow.Services;

namespace QueueFlow.Controllers
{
    //  provera da li je korisnik ili admin prijavljen 
    public abstract class ApiControllerBase : ControllerBase
    {
        protected readonly AuthService Auth;
        protected ApiControllerBase(AuthService auth)
        {
            Auth = auth;
        }
        // vraca null ako je sve u redu, inace odgovor sa greskom
        protected IActionResult CheckAdmin()
        {
            var user = Auth.GetCurrentUser(Request);
            if (user == null)
                return Unauthorized("Niste prijavljeni.");
            if (user.Role != Roles.Admin)
                return StatusCode(403, "Samo administrator ima pristup.");
            return null;
        }
    }
}