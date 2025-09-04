using HPCAA.Data;
using HPCAA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class NoticesController : Controller
{
    private readonly AppDbContext _context;

    public NoticesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var notices = await _context.Notices.OrderByDescending(n => n.Date).ToListAsync();
        return View(notices);
    }
}
