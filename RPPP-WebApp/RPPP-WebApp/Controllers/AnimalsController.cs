using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class AnimalsController : Controller
{
    private readonly ZooDbContext _context;

    public AnimalsController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "Nickname", string sortDirection = "asc")
    {
        try
        {
            var query = _context.Animals
                .Include(a => a.AnimalStatus)
                .Include(a => a.Enclosure)
                .AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "Nickname" => query.OrderByDescending(a => a.Nickname),
                    "SerialNumber" => query.OrderByDescending(a => a.SerialNumber),
                    "Enclosure" => query.OrderByDescending(a => a.Enclosure != null ? a.Enclosure.Name : ""),
                    "Status" => query.OrderByDescending(a => a.AnimalStatus != null ? a.AnimalStatus.Name : ""),
                    "IsGroup" => query.OrderByDescending(a => a.IsGroup),
                    _ => query.OrderByDescending(a => a.Nickname)
                };
            }
            else
            {
                query = sort switch
                {
                    "Nickname" => query.OrderBy(a => a.Nickname),
                    "SerialNumber" => query.OrderBy(a => a.SerialNumber),
                    "Enclosure" => query.OrderBy(a => a.Enclosure != null ? a.Enclosure.Name : ""),
                    "Status" => query.OrderBy(a => a.AnimalStatus != null ? a.AnimalStatus.Name : ""),
                    "IsGroup" => query.OrderBy(a => a.IsGroup),
                    _ => query.OrderBy(a => a.Nickname)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var animals = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(animals);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading animals: {ex.Message}";
            return View(new List<Animal>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.AnimalStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AnimalStatuses.OrderBy(s => s.Name).ToListAsync(), "StatusId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nickname,SerialNumber,IsGroup,GroupCount,StatusId,AcquisitionDate,AcquisitionMethod,Origin,MaintenanceCost,EnclosureId,Notes")] Animal animal)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(animal);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Animal created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating animal: {ex.Message}";
        }

        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.AnimalStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AnimalStatuses.OrderBy(s => s.Name).ToListAsync(), "StatusId", "Name");
        return View(animal);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                return NotFound();
            }

            ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.AnimalStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AnimalStatuses.OrderBy(s => s.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Page = page;
            return View(animal);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading animal: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AnimalId,Nickname,SerialNumber,IsGroup,GroupCount,StatusId,AcquisitionDate,AcquisitionMethod,Origin,MaintenanceCost,EnclosureId,Notes")] Animal animal, int? page)
    {
        if (id != animal.AnimalId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(animal);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Animal updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnimalExists(animal.AnimalId))
                    {
                        return NotFound();
                    }
                    throw;
                }

                if (page.HasValue)
                {
                    return RedirectToAction(nameof(Index), new { page = page.Value });
                }
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error updating animal: {ex.Message}";
        }

        ViewBag.Enclosures = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Enclosures.OrderBy(e => e.Name).ToListAsync(), "EnclosureId", "Name");
        ViewBag.AnimalStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.AnimalStatuses.OrderBy(s => s.Name).ToListAsync(), "StatusId", "Name");
        ViewBag.Page = page;
        return View(animal);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var animal = await _context.Animals
                .Include(a => a.AnimalStatus)
                .Include(a => a.Enclosure)
                .FirstOrDefaultAsync(m => m.AnimalId == id);

            if (animal == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(animal);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading animal: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal != null)
            {
                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Animal deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting animal: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool AnimalExists(int id)
    {
        return _context.Animals.Any(e => e.AnimalId == id);
    }
}

