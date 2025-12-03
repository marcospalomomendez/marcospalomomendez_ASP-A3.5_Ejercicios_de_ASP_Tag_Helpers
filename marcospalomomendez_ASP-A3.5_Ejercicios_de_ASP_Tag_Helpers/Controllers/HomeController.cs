using System.Diagnostics;
using marcospalomomendez_ASP_A3._5_Ejercicios_de_ASP_Tag_Helpers.Models;
using Microsoft.AspNetCore.Mvc;

namespace marcospalomomendez_ASP_A3._5_Ejercicios_de_ASP_Tag_Helpers.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
