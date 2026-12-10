using Microsoft.AspNetCore.Mvc;

namespace Milk_dash.Controllers
{
    public class Home : Controller
    {
        public IActionResult Index()
        {
            ViewBag.maage = "nitish";
            ViewData["Name"] = "Nitish";
            return View();
        }
    }
}
