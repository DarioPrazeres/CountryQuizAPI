using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    public class PlayerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
