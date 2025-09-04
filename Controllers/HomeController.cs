using HPCAA.Data;
using HPCAA.Models;
using HPCAA.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace HPCAA.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel
            {
                // Fetch Sliders
                Sliders = await _context.SliderImages
                    .OrderBy(s => s.Id)
                    .ToListAsync() ?? new System.Collections.Generic.List<SliderImage>(),

                // Fetch Upcoming Events (ignoring time part to avoid missing today’s events)
                UpcomingEvents = await _context.Events
                    .Where(e => e.Date.Date >= DateTime.Today)
                    .OrderBy(e => e.Date)
                    .ToListAsync() ?? new System.Collections.Generic.List<Event>(),

                // Fetch FAQs
                FAQs = await _context.FAQs
                    .OrderBy(f => f.Id)
                    .ToListAsync() ?? new System.Collections.Generic.List<FAQ>()
            };

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
