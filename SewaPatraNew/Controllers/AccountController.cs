using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SewaPatra.BusinessLayer;
using SewaPatra.Models;

namespace SewaPatra.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserRegisterService _userRegisterService;
        public AccountController(UserRegisterService userRegisterService)
        {
            _userRegisterService = userRegisterService;
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Register()
        {
            ViewBag.Message = TempData["Message"];
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(UserRegister userRegister)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (_userRegisterService.InsertUser(userRegister))
                    {
                        TempData["Message"] = "User Registered Successfully!";
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Username or Email already exists.");
                    }
                }
                TempData["Message"] = "User Registration Failed!";
                return RedirectToAction("Register");
            }
            catch
            {
                TempData["Message"] = "User Registration Failed!";
                return RedirectToAction("Register");
            }
        }
        public ActionResult Login()
        {
            ViewBag.Message = TempData["Message"];
            return View();
        }
        public ActionResult Edit(int id)
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        public ActionResult Delete(int id)
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
