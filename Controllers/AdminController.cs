using HPCAA.Data;
using HPCAA.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Threading.Tasks;

namespace HPCAA.Controllers
{
    [Authorize(Roles = "Admin")]  // Only admin can access
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Admin Dashboard
        public IActionResult Index()
        {
            return View();
        }

        #region Events Management

        public async Task<IActionResult> Events()
        {
            var events = await _context.Events.ToListAsync();
            return View(events);
        }

        public IActionResult CreateEvent()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(Event model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null)
                {
                    model.ImageUrl = await SaveImage(model.ImageFile, "events");
                }

                _context.Events.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Events));
            }
            return View(model);
        }

        public async Task<IActionResult> EditEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(Event model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null)
                {
                    model.ImageUrl = await SaveImage(model.ImageFile, "events");
                }
                _context.Events.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Events));
            }
            return View(model);
        }

        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Events));
        }

        #endregion

        #region Gallery Management

        public async Task<IActionResult> Gallery()
        {
            var photos = await _context.GalleryPhotos.ToListAsync();
            return View(photos);
        }

        public IActionResult CreateGalleryPhoto()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGalleryPhoto(GalleryPhoto model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null)
                {
                    model.ImageUrl = await SaveImage(model.ImageFile, "gallery");
                }
                _context.GalleryPhotos.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Gallery));
            }
            return View(model);
        }

        public async Task<IActionResult> EditGalleryPhoto(int id)
        {
            var photo = await _context.GalleryPhotos.FindAsync(id);
            if (photo == null) return NotFound();
            return View(photo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGalleryPhoto(GalleryPhoto model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null)
                {
                    model.ImageUrl = await SaveImage(model.ImageFile, "gallery");
                }
                _context.GalleryPhotos.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Gallery));
            }
            return View(model);
        }

        public async Task<IActionResult> DeleteGalleryPhoto(int id)
        {
            var photo = await _context.GalleryPhotos.FindAsync(id);
            if (photo == null) return NotFound();
            _context.GalleryPhotos.Remove(photo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Gallery));
        }

        #endregion

        #region Notices Management

        public async Task<IActionResult> Notices()
        {
            var notices = await _context.Notices.ToListAsync();
            return View(notices);
        }

        public IActionResult CreateNotice()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNotice(Notice model)
        {
            if (ModelState.IsValid)
            {
                _context.Notices.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Notices));
            }
            return View(model);
        }

        public async Task<IActionResult> EditNotice(int id)
        {
            var notice = await _context.Notices.FindAsync(id);
            if (notice == null) return NotFound();
            return View(notice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNotice(Notice model)
        {
            if (ModelState.IsValid)
            {
                _context.Notices.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Notices));
            }
            return View(model);
        }

        public async Task<IActionResult> DeleteNotice(int id)
        {
            var notice = await _context.Notices.FindAsync(id);
            if (notice == null) return NotFound();
            _context.Notices.Remove(notice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Notices));
        }

        #endregion


        #region Slider Images Management

        public async Task<IActionResult> Sliders()
        {
            var sliders = await _context.SliderImages.ToListAsync();
            return View(sliders);
        }

        public IActionResult CreateSlider()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSlider(SliderImage model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null)
                {
                    model.ImageUrl = await SaveImage(model.ImageFile, "slider");
                }
                _context.SliderImages.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Sliders));
            }
            return View(model);
        }

        public async Task<IActionResult> EditSlider(int id)
        {
            var slider = await _context.SliderImages.FindAsync(id);
            if (slider == null) return NotFound();
            return View(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSlider(SliderImage model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null)
                {
                    model.ImageUrl = await SaveImage(model.ImageFile, "slider");
                }
                _context.SliderImages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Sliders));
            }
            return View(model);
        }

        public async Task<IActionResult> DeleteSlider(int id)
        {
            var slider = await _context.SliderImages.FindAsync(id);
            if (slider == null) return NotFound();
            _context.SliderImages.Remove(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Sliders));
        }

        #endregion

        #region FAQ Management

        public async Task<IActionResult> FAQs()
        {
            var faqs = await _context.FAQs.ToListAsync();
            return View(faqs);
        }

        public IActionResult CreateFAQ()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFAQ(FAQ model)
        {
            if (ModelState.IsValid)
            {
                _context.FAQs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(FAQs));
            }
            return View(model);
        }

        public async Task<IActionResult> EditFAQ(int id)
        {
            var faq = await _context.FAQs.FindAsync(id);
            if (faq == null) return NotFound();
            return View(faq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFAQ(FAQ model)
        {
            if (ModelState.IsValid)
            {
                _context.FAQs.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(FAQs));
            }
            return View(model);
        }

        public async Task<IActionResult> DeleteFAQ(int id)
        {
            var faq = await _context.FAQs.FindAsync(id);
            if (faq == null) return NotFound();
            _context.FAQs.Remove(faq);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(FAQs));
        }

        #endregion

        #region Members Management

        // List all members
        public async Task<IActionResult> Members()
        {
            var members = await _context.Users.ToListAsync();
            return View(members);
        }

        // Delete a member
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMember(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var member = await _context.Users.FindAsync(id);
            if (member == null)
                return NotFound();

            _context.Users.Remove(member);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{member.Name} has been removed successfully!";
            return RedirectToAction("Members");
        }

        #endregion

        #region Helper: Save uploaded image file
        private async Task<string> SaveImage(IFormFile imageFile, string folderName)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", folderName);
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }
            return $"/uploads/{folderName}/" + uniqueFileName; // Return relative url for display
        }
        #endregion
    }
}
