using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MMTrips.Model;
using MMTrips.Service;

namespace MMTrips.UI.Controllers
{
    public class AccountController : Controller
    {

        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool status = _accountService.Register(model);
                if (status)
                {
                    return RedirectToAction("Login", "Account");
                }
                ModelState.AddModelError("", "Registration Failed");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login()
        {
            return View();
        }
    }
}
