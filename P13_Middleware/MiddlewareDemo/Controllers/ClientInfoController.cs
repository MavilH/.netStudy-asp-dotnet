using Microsoft.AspNetCore.Mvc;
using MiddlewareDemo.ClientInfoRepository;
using MiddlewareDemo.Models;

namespace MiddlewareDemo.Controllers
{
    public class ClientInfoController : Controller
    {

        private readonly IClientInfoRepository _clientInfoRepository;
        public ClientInfoController(IClientInfoRepository clientInfoRepository)
        {
            _clientInfoRepository = clientInfoRepository;
        }

        [Route("/clientinfo")]
        [HttpGet]
        public IActionResult GetClientInfo()
        {
            var item = HttpContext.Features.Get<ClientInfo>();
            //if (item == null)
            //{
            //    return NotFound("HAHA NGU");
            //}
            return Ok(item);
        }
    }
}
