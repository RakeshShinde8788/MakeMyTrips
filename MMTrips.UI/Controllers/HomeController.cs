using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MMTrips.UI.Models;

namespace MMTrips.UI.Controllers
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
            //change the name to user id
            string loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //ViewBag.IsRegisteredEmployee = _userService.GetById(Convert.ToInt32(loggedInUserId));
            return View();
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}
