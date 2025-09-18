using Microsoft.AspNetCore.Mvc;
using myfirstproject.Database;
using myfirstproject.Models;

namespace myfirstproject.Controllers
{
    public class AdminController : Controller
    {
        private readonly sqlcontext _context;

        public AdminController(sqlcontext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            var testimonials = _context.Testimonials.ToList();
            return View(testimonials);

        }

        public IActionResult Users()
        {
            var users = _context.Profiles.ToList();
            return View(users);
        }
        public IActionResult UserDetails(int id)
        {
            var user = _context.Profiles.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        public IActionResult DeleteProfile(int id)
        {
            var user = _context.Profiles.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _context.Profiles.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Users");
        }

        public IActionResult ManageUsers()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult ViewUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(UserModel updatedUser)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Update(updatedUser);
                _context.SaveChanges();
                return RedirectToAction("ManageUsers");
            }

            return View(updatedUser);
        }

        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();
            return RedirectToAction("ManageUsers");
        }
        public IActionResult ManageMessages()
        {
            var messages = _context.Messages
        .OrderByDescending(m => m.SentAt)
        .ToList();

            return View(messages);
        }

        public IActionResult DeleteMessage(int id)
        {
            var msg = _context.Messages.FirstOrDefault(m => m.MessageId == id);
            if (msg == null)
                return NotFound();

            _context.Messages.Remove(msg);
            _context.SaveChanges();

            return RedirectToAction("ManageMessages");
        }

        
        public IActionResult ManageContacts()
        {
            var contacts = _context.Contacts.ToList();
            return View(contacts);
        }

        public IActionResult DeleteContact(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(c => c.ContactId == id);
            if (contact == null) return NotFound();

            _context.Contacts.Remove(contact);
            _context.SaveChanges();
            return RedirectToAction("ManageContacts");
        }

        public IActionResult ManageServices()
        {
            var services = _context.tblService
                .OrderByDescending(s => s.SubscribedAt)
                .ToList();

            return View(services);
        }

        public IActionResult DeleteService(int id)
        {
            var service = _context.tblService.FirstOrDefault(s => s.Id == id);
            if (service == null) return NotFound();

            _context.tblService.Remove(service);
            _context.SaveChanges();

            return RedirectToAction("ManageServices");
        }
        // Show all friend requests to admin
        public IActionResult FriendRequests()
        {
            var requests = _context.tblfriends
                .OrderByDescending(f => f.SentAt)
                .ToList();

            return View(requests);
        }

        // Optional: Update status (Accept/Reject)
        [HttpPost]
        public IActionResult UpdateFriendStatus(int id, string status)
        {
            var request = _context.tblfriends.FirstOrDefault(f => f.Id == id);
            if (request == null)
                return NotFound();

            request.Status = status;
            _context.SaveChanges();

            return RedirectToAction("FriendRequests");
        }

        // Optional: Delete request
        public IActionResult DeleteFriendRequest(int id)
        {
            var request = _context.tblfriends.FirstOrDefault(f => f.Id == id);
            if (request == null)
                return NotFound();

            _context.tblfriends.Remove(request);
            _context.SaveChanges();

            return RedirectToAction("FriendRequests");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "User");
        }

        [HttpPost]
        public async Task<IActionResult> ApproveTestimonial(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial != null)
            {
                testimonial.IsApproved = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial != null)
            {
                _context.Testimonials.Remove(testimonial);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Dashboard");
        }
    }
}
