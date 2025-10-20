using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    public class ProgressController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
