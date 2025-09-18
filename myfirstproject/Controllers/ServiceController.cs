using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myfirstproject.Database;
using myfirstproject.Models;

namespace myfirstproject.Controllers
{
    public class ServicesController : Controller
    {
        private readonly sqlcontext _context;

        public ServicesController(sqlcontext context)
        {
            _context = context;
        }

        // GET: Services/Subscribe
        public IActionResult Subscribe()
        {
            return View();
        }

        // POST: Services/Subscribe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(ServiceModel subscription)
        {
            if (ModelState.IsValid)
            {
                _context.tblService.Add(subscription);
                await _context.SaveChangesAsync();

                ViewBag.Message = "Services activated successfully!";
                return View();
            }

            return View(subscription);
        }
    }
}
