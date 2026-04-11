using CAYONA_Act4.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CAYONA_Act4.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Film()
        {
            return View();
        }

        public IActionResult FilmGallery()
        {
            return View();
        }

        public IActionResult BinondoGallery()
        {
            return View();
        }


        public IActionResult About()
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
