using HPCAA.Data;
using HPCAA.Models;
using HPCAA.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HPCAA.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: /Profile/Index
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                // Optionally create default profile here or redirect to Edit
                TempData["SuccessMessage"] = "Please complete your profile.";
                return RedirectToAction("Edit");
            }

            var model = new ProfileViewModel
            {
                FullName = profile.FullName,
                Profession = profile.Profession,
                Location = profile.Location,
                ContactEmail = profile.ContactEmail,
                PhoneNumber = profile.PhoneNumber,
                ProfilePicUrl = profile.ProfilePicUrl,
                SchoolName = profile.SchoolName,
                CollegeName = profile.CollegeName,
                CollegeBatch = profile.CollegeBatch,
                UniversityName = profile.UniversityName,
                LinkedInUrl = profile.LinkedInUrl,
                FacebookUrl = profile.FacebookUrl,
                TwitterUrl = profile.TwitterUrl,
                InstagramUrl = profile.InstagramUrl,
                AboutMe = profile.AboutMe,
                PersonalBio = profile.PersonalBio,
                ProfessionalInterests = profile.ProfessionalInterests
            };

            return View(model);
        }

        // GET: /Profile/Edit
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                // Return empty form if profile not exists
                return View(new ProfileViewModel());
            }

            var model = new ProfileViewModel
            {
                FullName = profile.FullName,
                Profession = profile.Profession,
                Location = profile.Location,
                ContactEmail = profile.ContactEmail,
                PhoneNumber = profile.PhoneNumber,
                ProfilePicUrl = profile.ProfilePicUrl,
                SchoolName = profile.SchoolName,
                CollegeName = profile.CollegeName,
                CollegeBatch = profile.CollegeBatch,
                UniversityName = profile.UniversityName,
                LinkedInUrl = profile.LinkedInUrl,
                FacebookUrl = profile.FacebookUrl,
                TwitterUrl = profile.TwitterUrl,
                InstagramUrl = profile.InstagramUrl,
                AboutMe = profile.AboutMe,
                PersonalBio = profile.PersonalBio,
                ProfessionalInterests = profile.ProfessionalInterests
            };

            return View(model);
        }

        // POST: /Profile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel model, IFormFile? ProfileImage)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new UserProfile { UserId = userId };
                _context.UserProfiles.Add(profile);
            }

            // Update fields
            profile.FullName = model.FullName;
            profile.Profession = model.Profession;
            profile.Location = model.Location;
            profile.ContactEmail = model.ContactEmail;
            profile.PhoneNumber = model.PhoneNumber;
            profile.SchoolName = model.SchoolName;
            profile.CollegeName = model.CollegeName;
            profile.CollegeBatch = model.CollegeBatch;
            profile.UniversityName = model.UniversityName;
            profile.LinkedInUrl = model.LinkedInUrl;
            profile.FacebookUrl = model.FacebookUrl;
            profile.TwitterUrl = model.TwitterUrl;
            profile.InstagramUrl = model.InstagramUrl;
            profile.AboutMe = model.AboutMe;
            profile.PersonalBio = model.PersonalBio;
            profile.ProfessionalInterests = model.ProfessionalInterests;

            // Handle profile picture upload
            if (ProfileImage != null && ProfileImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImage.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ProfileImage.CopyToAsync(stream);
                }

                profile.ProfilePicUrl = "/uploads/profiles/" + fileName;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("Index");
        }
    }
}
