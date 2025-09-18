using Microsoft.AspNetCore.Mvc;
using myfirstproject.Database;
using myfirstproject.Models;

namespace myfirstproject.Controllers
{
    public class MyController : Controller
    {
        private readonly sqlcontext sc;

        public MyController(sqlcontext sc1)
        {
            this.sc = sc1;
        }

        public IActionResult Home()
        {
            var approved = sc.Testimonials
                             .Where(t => t.IsApproved)
                             .ToList();

            return View(approved);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitTestimonial(MyModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = HttpContext.Session.GetInt32("UserId"); 
                if (userId != null)
                {
                    model.UserId = userId.Value;
                    model.SubmittedAt = DateTime.Now;
                    model.IsApproved = false;

                    sc.Testimonials.Add(model);
                    await sc.SaveChangesAsync();

                    TempData["Message"] = "Thank you for your testimonial! It will be visible once approved by Admin.";
                }

                return RedirectToAction("Home");
            }

            return View("Home", sc.Testimonials.Where(t => t.IsApproved).ToList());
        }



    }
}
