using Microsoft.AspNetCore.Mvc;
using myfirstproject.Database;
using myfirstproject.Models;
using System.Threading.Tasks;
using System.Linq;

namespace myfirstproject.Controllers
{
    public class ContactsController : Controller
    {
        private readonly sqlcontext _context;

        public ContactsController(sqlcontext context)
        {
            _context = context;
        }

        // GET: Contacts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contacts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactModel contact)
        {
            if (ModelState.IsValid)
            {
                _context.Contacts.Add(contact);
                await _context.SaveChangesAsync();

                ViewBag.Message = "Contact added successfully.";
                ModelState.Clear();
                return View();
            }
            return View(contact);
        }

        // GET: Admin view of all contacts
        public IActionResult Index()
        {
            var contacts = _context.Contacts.ToList();
            return View(contacts);
        }

        // Delete Contact
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
