using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    public class CountryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
