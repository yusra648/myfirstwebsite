using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myfirstproject.Database;
using myfirstproject.Helpers;
using myfirstproject.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace myfirstproject.Controllers
{
    public class UserController : Controller
    {
        private readonly sqlcontext _context;
        private readonly EmailHelper _emailHelper;

        public UserController(sqlcontext context, EmailHelper emailHelper)
        {
            _context = context;
            _emailHelper = emailHelper;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_context.Users.Any(u => u.MobileNumber == model.MobileNumber || u.Email == model.Email))
            {
                ModelState.AddModelError("", "Email or mobile number already registered.");
                return View(model);
            }

            model.VerificationCode = new Random().Next(100000, 999999).ToString();
            _context.Users.Add(model);
            _context.SaveChanges();

            HttpContext.Session.SetString("VerificationCode", model.VerificationCode);
            HttpContext.Session.SetString("PendingEmail", model.Email);

            var body = $"Your verification code is: <strong>{model.VerificationCode}</strong>";
            await _emailHelper.SendEmailAsync(model.Email, "Email Verification", body);

            return RedirectToAction("Verify");
        }
        

        [HttpGet]
        public IActionResult Verify()
        {
            ViewBag.Email = HttpContext.Session.GetString("PendingEmail");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Verify(string enteredCode)
        {
            var code = HttpContext.Session.GetString("VerificationCode");
            var email = HttpContext.Session.GetString("PendingEmail");

            if (code == null || email == null)
                return RedirectToAction("Register");

            var user = _context.Users.SingleOrDefault(u => u.Email == email && u.VerificationCode == code);
            if (user != null && enteredCode == code)
            {
                user.VerificationCode = null;
                _context.SaveChanges();

                HttpContext.Session.Remove("VerificationCode");
                HttpContext.Session.Remove("PendingEmail");

                return RedirectToAction("Login", "User");
            }

            ViewBag.Error = "Incorrect code. Try again.";
            ViewBag.Email = email;
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .SingleOrDefault(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

           
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetInt32("UserId", user.UserId);   

           
            if (email.ToLower() == "waseemneha289@gmail.com")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                HttpContext.Session.SetString("IsAdmin", "false");
                return RedirectToAction("Home", "My");
            }
        }



        [HttpGet]
        public IActionResult ExpireVerification()
        {
            var email = HttpContext.Session.GetString("PendingEmail");

            if (email != null)
            {
                var user = _context.Users.SingleOrDefault(u => u.Email == email && u.VerificationCode != null);
                if (user != null)
                {
                    _context.Users.Remove(user);
                    _context.SaveChanges();
                }

                HttpContext.Session.Remove("VerificationCode");
                HttpContext.Session.Remove("PendingEmail");
            }

            TempData["ErrorMessage"] = "Your verification code expired. Please register again.";
            return RedirectToAction("Register", "User");
        }


        public IActionResult Dashboard()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }

            ViewBag.Username = username;
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // saare session delete
            return RedirectToAction("Login", "User");
        }


    }
}
