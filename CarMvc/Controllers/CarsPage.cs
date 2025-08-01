using Microsoft.AspNetCore.Mvc;

namespace CarMvc.Controllers
{
    public class CarsPage : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
