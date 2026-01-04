using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class HomeController : Controller
{
    private readonly ZooDbContext _context;

    public HomeController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var locations = await _context.Locations
                .Include(l => l.LocationType)
                .Include(l => l.Enclosures)
                .OrderBy(l => l.Name)
                .Take(10)
                .ToListAsync();
            return View(locations);
        }
        catch
        {
            return View(new List<Location>());
        }
    }
}
