using Microsoft.AspNetCore.Mvc;

namespace primeraApi.Controllers
{
     
    public class OuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
