using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_BLOG2.Models;

namespace MVC_BLOG2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
