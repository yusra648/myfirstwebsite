using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using myfirstproject.Database;
using myfirstproject.Helpers;
using myfirstproject.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace myfirstproject.Controllers
{
    public class MessageController : Controller
    {
        private readonly sqlcontext _context;
        private readonly EmailHelper _emailHelper;

        public MessageController(sqlcontext context, EmailHelper emailHelper)
        {
            _context = context;
            _emailHelper = emailHelper;
        }

        // GET: /Message/Send
        [HttpGet]
        public IActionResult Send()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToAction("Login", "User");

            // Accepted friends (show the other person's email)
            var friends = _context.tblfriends
                .Where(f => (f.SenderEmail == userEmail || f.ReceiverEmail == userEmail) && f.Status == "Accepted")
                .Select(f => f.SenderEmail == userEmail ? f.ReceiverEmail : f.SenderEmail)
                .Distinct()
                .ToList();

            ViewBag.Friends = friends;

            // Optional: recent messages (passed as model)
            var messages = _context.Messages
                .Where(m => m.FromEmail == userEmail || m.ToEmail == userEmail)
                .OrderByDescending(m => m.SentAt)
                .ToList();

            return View(messages); // View: Views/Message/Send.cshtml
        }

        // POST: /Message/SendToFriend  (unlimited)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendToFriend(string friendEmail, string friendMessage)
        {
            var fromUser = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(fromUser))
                return RedirectToAction("Login", "User");

            if (string.IsNullOrWhiteSpace(friendEmail) || string.IsNullOrWhiteSpace(friendMessage))
            {
                TempData["Error"] = "Friend email and message are required.";
                return RedirectToAction(nameof(Send));
            }

            var subject = "New Message from TextGlob";
            var body = $"You received a new message from {fromUser}: <br/><br/><b>{friendMessage}</b>";

            var success = await _emailHelper.SendEmailAsync(friendEmail, subject, body);

            if (success)
            {
                _context.Messages.Add(new MessageModel
                {
                    FromEmail = fromUser,
                    ToEmail = friendEmail,
                    Content = friendMessage,
                    SentAt = DateTime.Now
                });
                await _context.SaveChangesAsync();

                TempData["FriendSuccess"] = "Message sent successfully to your friend!";
            }
            else
            {
                TempData["Error"] = "Failed to send message to friend.";
            }

            return RedirectToAction(nameof(Send));
        }

        // POST: /Message/SendToNonFriend  (limit 5/day per recipient)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendToNonFriend(string nonFriendEmail, string nonFriendMessage)
        {
            var fromUser = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(fromUser))
                return RedirectToAction("Login", "User");

            if (string.IsNullOrWhiteSpace(nonFriendEmail) || string.IsNullOrWhiteSpace(nonFriendMessage))
            {
                TempData["Error"] = "Email and message are required.";
                return RedirectToAction(nameof(Send));
            }

            var today = DateTime.Today;
            var sentCount = _context.Messages
                .Count(m => m.FromEmail == fromUser
                         && m.ToEmail == nonFriendEmail
                         && m.SentAt.Date == today);

            if (sentCount >= 5)
            {
                TempData["Error"] = "You can only send 5 messages per day to the same non-friend.";
                return RedirectToAction(nameof(Send));
            }

            var subject = "New Message from TextGlob";
            var body = $"You received a message from {fromUser}: <br/><br/><b>{nonFriendMessage}</b>";

            var success = await _emailHelper.SendEmailAsync(nonFriendEmail, subject, body);

            if (success)
            {
                _context.Messages.Add(new MessageModel
                {
                    FromEmail = fromUser,
                    ToEmail = nonFriendEmail,
                    Content = nonFriendMessage,
                    SentAt = DateTime.Now
                });
                await _context.SaveChangesAsync();

                TempData["NonFriendSuccess"] = "Message sent successfully to non-friend!";
            }
            else
            {
                TempData["Error"] = "Failed to send message to non-friend.";
            }

            return RedirectToAction(nameof(Send));
        }
    }
}
