using Microsoft.AspNetCore.Mvc;
using ModelBindingDemo.Models;

namespace ModelBindingDemo.Controllers
{
    public class DemoController : Controller
    {
        //[HttpGet("{id}")]
        public IActionResult Index(Person person)
        {
            return Content($"id: {person.Id}, name: {person.Name}, yob: {person.Yob}, ModelState: {ModelState.IsValid}"); 

        }
    }
}
