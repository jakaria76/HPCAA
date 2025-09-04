using HPCAA.Data;
using HPCAA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HPCAA.Controllers
{
    public class EventsController : Controller
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return BadRequest(); // no need to pass Request here
            }

            var ev = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }


        // Optional: Index action
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .OrderBy(e => e.Date)
                .ToListAsync();

            return View(events);
        }
    }
}
