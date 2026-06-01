using Microsoft.AspNetCore.Mvc;
using PartialViewsTask2.Models;
using System.Diagnostics;

namespace PartialViewsTask2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Page2()
        {
            return View();
        }

        public IActionResult Menu1()
        {
            return View();
        }

        public IActionResult Menu2()
        {
            return View();
        }

        public IActionResult Menu3()
        {
            return View();
        }
    }
}
