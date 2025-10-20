using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    public class QuestionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
