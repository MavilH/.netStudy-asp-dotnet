using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace RateLimitingDemo.Controllers
{
    public class ApiController1 : Controller
    {
        [Route("/api/v1/time")]
        [HttpGet]
        [EnableRateLimiting("ConcurrencyLimit")]
        public IActionResult CurrentTime()
        {
            var currentTime = DateTime.Now.ToString();
            return Ok(currentTime);
        }
    }
}
