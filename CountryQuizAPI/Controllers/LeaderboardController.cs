using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    public class LeaderboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
