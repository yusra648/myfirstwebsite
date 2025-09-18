using Microsoft.AspNetCore.Mvc;
using myfirstproject.Database;
using myfirstproject.Models;

namespace myfirstproject.Controllers
{
    public class ProfileController : Controller
    {
        private readonly sqlcontext _context;
        private readonly IWebHostEnvironment _env;

        public ProfileController(sqlcontext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(_image img)
        {
            string fileName = "";

            if (img != null && img.Photo != null && img.Photo.Length > 0)
            {
                string uploadFolder = Path.Combine(_env.WebRootPath, "Uploads");
                fileName = Guid.NewGuid().ToString() + "_" + img.Photo.FileName;
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    img.Photo.CopyTo(stream);
                }

                ProfileModel data = new ProfileModel
                {
                    Name = img.Name,
                    Gender = img.Gender,
                    DateOfBirth = img.DateOfBirth,
                    MaritalStatus = img.MaritalStatus,
                    Address = img.Address,
                    Email = img.Email,
                    Hobbies = img.Hobbies,
                    Likes = img.Likes,
                    Dislikes = img.Dislikes,
                    FavoriteCuisines = img.FavoriteCuisines,
                    Sports = img.Sports,
                    Image = fileName,
                    Qualification = img.Qualification,
                    School = img.School,
                    College = img.College,
                    WorkStatus = img.WorkStatus,
                    Organization = img.Organization,
                    Designation = img.Designation
                };

                _context.Profiles.Add(data);
                _context.SaveChanges();

                ViewBag.Message = "Profile Saved Successfully";
                return RedirectToAction("Create" , "Profile");
            }

            return View();
        }



        public IActionResult Success()
        {
            return View();
        }
    }
}
