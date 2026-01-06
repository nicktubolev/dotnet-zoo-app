using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;
using TaskModel = RPPP_WebApp.Models.Task;

namespace RPPP_WebApp.Controllers;

public class TasksController : Controller
{
    private readonly ZooDbContext _context;

    public TasksController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "Title", string sortDirection = "asc")
    {
        try
        {
            var query = _context.Tasks
                .Include(t => t.TaskStatus)
                .Include(t => t.AssignedEmployee)
                .AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "Title" => query.OrderByDescending(t => t.Title),
                    "Type" => query.OrderByDescending(t => t.Type),
                    "Status" => query.OrderByDescending(t => t.TaskStatus != null ? t.TaskStatus.Name : ""),
                    "AssignedTo" => query.OrderByDescending(t => t.AssignedEmployee != null ? t.AssignedEmployee.LastName : ""),
                    "ScheduledAt" => query.OrderByDescending(t => t.ScheduledAt),
                    "Cost" => query.OrderByDescending(t => t.Cost),
                    _ => query.OrderByDescending(t => t.Title)
                };
            }
            else
            {
                query = sort switch
                {
                    "Title" => query.OrderBy(t => t.Title),
                    "Type" => query.OrderBy(t => t.Type),
                    "Status" => query.OrderBy(t => t.TaskStatus != null ? t.TaskStatus.Name : ""),
                    "AssignedTo" => query.OrderBy(t => t.AssignedEmployee != null ? t.AssignedEmployee.LastName : ""),
                    "ScheduledAt" => query.OrderBy(t => t.ScheduledAt),
                    "Cost" => query.OrderBy(t => t.Cost),
                    _ => query.OrderBy(t => t.Title)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var tasks = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(tasks);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading tasks: {ex.Message}";
            return View(new List<TaskModel>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.TaskStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.TaskStatuses.OrderBy(ts => ts.Name).ToListAsync(), "StatusId", "Name");
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,Type,AssignedTo,ScheduledAt,CompletedAt,StatusId,Cost")] TaskModel task)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(task);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Task created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating task: {ex.Message}";
        }

        ViewBag.TaskStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.TaskStatuses.OrderBy(ts => ts.Name).ToListAsync(), "StatusId", "Name");
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        return View(task);
    }

    public async Task<IActionResult> Edit(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            ViewBag.TaskStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.TaskStatuses.OrderBy(ts => ts.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Page = page;
            return View(task);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading task: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TaskId,Title,Description,Type,AssignedTo,ScheduledAt,CompletedAt,StatusId,Cost")] TaskModel task, int? page)
    {
        if (id != task.TaskId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(task);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Task updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskExists(task.TaskId))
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
            TempData["ErrorMessage"] = $"Error updating task: {ex.Message}";
        }

        ViewBag.TaskStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.TaskStatuses.OrderBy(ts => ts.Name).ToListAsync(), "StatusId", "Name");
        ViewBag.Employees = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToListAsync(), "UserId", "LastName");
        ViewBag.Page = page;
        return View(task);
    }

    public async Task<IActionResult> Delete(int? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var task = await _context.Tasks
                .Include(t => t.TaskStatus)
                .Include(t => t.AssignedEmployee)
                .FirstOrDefaultAsync(m => m.TaskId == id);

            if (task == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(task);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading task: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? page)
    {
        try
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Task deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting task: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool TaskExists(int id)
    {
        return _context.Tasks.Any(e => e.TaskId == id);
    }
}

