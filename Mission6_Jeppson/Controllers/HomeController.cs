using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6_Jeppson.Models;

namespace Mission6_Jeppson.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult MovieList()
        {
            return View();
        }

        public IActionResult GetToKnow()
        {
            return View();
        }
    }
}
