using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using myfirstproject.Database;
using myfirstproject.Models;
using System.Linq;
using System.Threading.Tasks;

namespace myfirstproject.Controllers
{
    public class FriendController : Controller
    {
        private readonly sqlcontext _context;

        public FriendController(sqlcontext context)
        {
            _context = context;
        }

        // GET: Show all friend requests & friends list
        public IActionResult Index()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "User");
            }

            // Jitne bhi requests user ke related hain
            var friends = _context.tblfriends
                .Where(f => f.SenderEmail == userEmail || f.ReceiverEmail == userEmail)
                .OrderByDescending(f => f.SentAt)
                .ToList();

            ViewBag.UserEmail = userEmail;

            return View(friends);
        }

        // POST: Send Friend Request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequest(string receiverEmail)
        {
            var senderEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(senderEmail))
            {
                return RedirectToAction("Login", "User");
            }

            if (string.IsNullOrEmpty(receiverEmail))
            {
                TempData["Error"] = "Receiver email is required.";
                return RedirectToAction("Index");
            }

            if (receiverEmail == senderEmail)
            {
                TempData["Error"] = "You cannot send request to yourself!";
                return RedirectToAction("Index");
            }

            // Duplicate check
            var alreadyExists = _context.tblfriends.Any(f =>
                (f.SenderEmail == senderEmail && f.ReceiverEmail == receiverEmail) ||
                (f.SenderEmail == receiverEmail && f.ReceiverEmail == senderEmail));

            if (alreadyExists)
            {
                TempData["Error"] = "Friend request already exists!";
                return RedirectToAction("Index");
            }

            var request = new FriendModel
            {
                SenderEmail = senderEmail,
                ReceiverEmail = receiverEmail
            };

            _context.tblfriends.Add(request);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Friend request sent successfully!";
            return RedirectToAction("Index");
        }

        // POST: Accept Friend Request
        [HttpPost]
        public async Task<IActionResult> AcceptRequest(int id)
        {
            var request = _context.tblfriends.FirstOrDefault(f => f.Id == id);
            if (request != null)
            {
                request.Status = "Accepted";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Friend request accepted!";
            }
            return RedirectToAction("Index");
        }

        // POST: Reject Friend Request
        [HttpPost]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var request = _context.tblfriends.FirstOrDefault(f => f.Id == id);
            if (request != null)
            {
                request.Status = "Rejected";
                await _context.SaveChangesAsync();
                TempData["Error"] = "Friend request rejected!";
            }
            return RedirectToAction("Index");
        }
    }
}
