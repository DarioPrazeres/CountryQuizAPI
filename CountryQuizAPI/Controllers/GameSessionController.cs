using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    public class GameSessionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
