using ICT272Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ICT272Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Subject()
        {
            ViewBag.SubjectCode = "ICT272";
            ViewBag.SubjectName = "Web Development";
            ViewBag.Price = 1200;
            return View();
        }

        public IActionResult StoreLocations()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(string Name, string Email, string Subject, string Message)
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
