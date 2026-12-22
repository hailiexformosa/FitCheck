using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCheck.Web.Controllers
{
    [Authorize]
    [Route("api/security")]
    public class SecurityController : Controller
    {
        private readonly IAntiforgery antiforgery;

        public SecurityController(
            IAntiforgery antiforgery)
        {
            this.antiforgery = antiforgery;
        }

        [HttpGet("csrf-token")]
        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult GetCsrfToken()
        {
            var tokens =
                antiforgery.GetAndStoreTokens(HttpContext);

            return Ok(new
            {
                token = tokens.RequestToken
            });
        }
    }
}