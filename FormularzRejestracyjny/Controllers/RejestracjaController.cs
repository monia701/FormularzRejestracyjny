using FormularzRejestracyjny.Models;
using Microsoft.AspNetCore.Mvc;

namespace FormularzRejestracyjny.Controllers
{
    public class RejestracjaController : Controller
    {
        private static readonly List<string> Miasta = new()
        {
            "Warszawa",
            "Kraków",
            "Wrocław",
            "Gdańsk",
            "Poznań"
        };

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Miasta = Miasta;
            return View(new RejestracjaModel());
        }

        [HttpPost]
        public IActionResult Index(RejestracjaModel model)
        {
            ViewBag.Miasta = Miasta;

            if (ModelState.IsValid)
            {
                return View("Sukces", model);
            }

            return View(model);
        }
    }
}
