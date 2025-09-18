using Microsoft.AspNetCore.Mvc;
using myfirstproject.Database;
using myfirstproject.Models;

namespace myfirstproject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly sqlcontext _context;

        public DashboardController(sqlcontext context)
        {
            _context = context;
        }
        public IActionResult Home()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            var userTestimonials = _context.Testimonials
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.SubmittedAt)
                .ToList();

            var email = HttpContext.Session.GetString("UserEmail");
            ProfileModel userProfile = null;
            if (!string.IsNullOrEmpty(email))
            {
                userProfile = _context.Profiles.FirstOrDefault(p => p.Email == email);
            }

            ViewBag.Profile = userProfile;

            return View(userTestimonials);
        }






        [HttpPost]
        public IActionResult DeleteMyTestimonial(int id)
        {
            var testimonial = _context.Testimonials.FirstOrDefault(t => t.Id == id);
            if (testimonial != null)
            {
                _context.Testimonials.Remove(testimonial);
                _context.SaveChanges();
            }
            return RedirectToAction("Home");
        }

        public IActionResult EditProfil()
        {
            // Assuming only one profile per user for now
            var profile = _context.Profiles.FirstOrDefault(); // You can filter by logged-in user if needed
            if (profile == null)
            {
                return RedirectToAction("Dashboard", "EditProfil"); 
            }

            return View(profile);
        }
        [HttpPost]
        public IActionResult EditProfil(ProfileModel updatedProfile, IFormFile NewPhoto)
        {
            var existingProfile = _context.Profiles.FirstOrDefault(p => p.Id == updatedProfile.Id);
            if (existingProfile == null)
                return NotFound();

            if (NewPhoto != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(NewPhoto.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    NewPhoto.CopyTo(stream);
                }

                existingProfile.Image = fileName;
            }

            // Update fields manually
            existingProfile.Name = updatedProfile.Name;
            existingProfile.Gender = updatedProfile.Gender;
            existingProfile.DateOfBirth = updatedProfile.DateOfBirth;
            existingProfile.MaritalStatus = updatedProfile.MaritalStatus;
            existingProfile.Address = updatedProfile.Address;
            existingProfile.Email = updatedProfile.Email;
            existingProfile.Hobbies = updatedProfile.Hobbies;
            existingProfile.Likes = updatedProfile.Likes;
            existingProfile.Dislikes = updatedProfile.Dislikes;
            existingProfile.FavoriteCuisines = updatedProfile.FavoriteCuisines;
            existingProfile.Sports = updatedProfile.Sports;
            existingProfile.Qualification = updatedProfile.Qualification;
            existingProfile.School = updatedProfile.School;
            existingProfile.College = updatedProfile.College;
            existingProfile.WorkStatus = updatedProfile.WorkStatus;
            existingProfile.Organization = updatedProfile.Organization;
            existingProfile.Designation = updatedProfile.Designation;

            _context.Profiles.Update(existingProfile);
            _context.SaveChanges();

            return RedirectToAction("Dashboard", "EditProfil");

        }
        public IActionResult DeleteProfile(int id)
        {
            var profile = _context.Profiles.FirstOrDefault(p => p.Id == id);
            if (profile != null)
            {
                _context.Profiles.Remove(profile);
                _context.SaveChanges();
            }

            return RedirectToAction("EditProfil");
        }



        public IActionResult Contacts()
        {
            var contacts = _context.Contacts.ToList();
            return View(contacts);
        }

        public IActionResult DeleteContact(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(c => c.ContactId == id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                _context.SaveChanges();
            }

            return RedirectToAction("Contacts");
        }


        public IActionResult Friends()
        {
            var currentUserEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(currentUserEmail))
            {
                return RedirectToAction("Login", "User");
            }

            var sentRequests = _context.tblfriends
                .Where(f => f.SenderEmail == currentUserEmail)
                .ToList();

            var receivedRequests = _context.tblfriends
                .Where(f => f.ReceiverEmail == currentUserEmail)
                .ToList();

            ViewBag.Sent = sentRequests;
            ViewBag.Received = receivedRequests;
            ViewBag.UserEmail = currentUserEmail;

            return View();
        }



        public IActionResult DeleteFriendRequest(int id)
        {
            var request = _context.tblfriends.FirstOrDefault(f => f.Id == id);
            if (request != null)
            {
                _context.tblfriends.Remove(request);
                _context.SaveChanges();
            }

            return RedirectToAction("Friends");
        }


        public IActionResult Messages()
        {
            var messages = _context.Messages.ToList();
            return View(messages);
        }

        public IActionResult DeleteMessage(int id)
        {
            var message = _context.Messages.FirstOrDefault(m => m.MessageId == id);
            if (message != null)
            {
                _context.Messages.Remove(message);
                _context.SaveChanges();
            }

            return RedirectToAction("Messages");
        }

        public IActionResult EditMessage(int id)
        {
            var message = _context.Messages.FirstOrDefault(m => m.MessageId == id);
            if (message == null)
                return NotFound();

            return View(message);
        }

        [HttpPost]
        public IActionResult EditMessage(MessageModel updatedMessage)
        {
            if (ModelState.IsValid)
            {
                _context.Messages.Update(updatedMessage);
                _context.SaveChanges();
                return RedirectToAction("Messages");
            }

            return View(updatedMessage);
        }

        public IActionResult Services()
        {
            // Replace this with logged-in user's identifier if needed
            var allServices = _context.tblService.ToList();
            return View(allServices);
        }

        public IActionResult DeleteService(int id)
        {
            var service = _context.tblService.FirstOrDefault(s => s.Id == id);
            if (service != null)
            {
                _context.tblService.Remove(service);
                _context.SaveChanges();
            }

            return RedirectToAction("Services");
        }
    }
}
