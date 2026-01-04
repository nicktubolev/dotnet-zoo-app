using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPPP_WebApp.Models;

namespace RPPP_WebApp.Controllers;

public class EmployeesController : Controller
{
    private readonly ZooDbContext _context;

    public EmployeesController(ZooDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string sort = "LastName", string sortDirection = "asc")
    {
        try
        {
            var query = _context.Employees
                .Include(e => e.Role)
                .Include(e => e.EmploymentType)
                .Include(e => e.EmployeeStatus)
                .AsQueryable();

            if (sortDirection == "desc")
            {
                query = sort switch
                {
                    "FirstName" => query.OrderByDescending(e => e.FirstName),
                    "LastName" => query.OrderByDescending(e => e.LastName),
                    "Email" => query.OrderByDescending(e => e.Email),
                    "Role" => query.OrderByDescending(e => e.Role != null ? e.Role.Name : ""),
                    "EmploymentType" => query.OrderByDescending(e => e.EmploymentType != null ? e.EmploymentType.Name : ""),
                    "Status" => query.OrderByDescending(e => e.EmployeeStatus != null ? e.EmployeeStatus.Name : ""),
                    _ => query.OrderByDescending(e => e.LastName)
                };
            }
            else
            {
                query = sort switch
                {
                    "FirstName" => query.OrderBy(e => e.FirstName),
                    "LastName" => query.OrderBy(e => e.LastName),
                    "Email" => query.OrderBy(e => e.Email),
                    "Role" => query.OrderBy(e => e.Role != null ? e.Role.Name : ""),
                    "EmploymentType" => query.OrderBy(e => e.EmploymentType != null ? e.EmploymentType.Name : ""),
                    "Status" => query.OrderBy(e => e.EmployeeStatus != null ? e.EmployeeStatus.Name : ""),
                    _ => query.OrderBy(e => e.LastName)
                };
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var employees = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.Sort = sort;
            ViewBag.SortDirection = sortDirection;
            ViewBag.TotalCount = totalCount;

            return View(employees);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading employees: {ex.Message}";
            return View(new List<Employee>());
        }
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Roles.OrderBy(r => r.Name).ToListAsync(), "RoleId", "Name");
        ViewBag.EmploymentTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmploymentTypes.OrderBy(et => et.Name).ToListAsync(), "TypeId", "Name");
        ViewBag.EmployeeStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmployeeStatuses.OrderBy(es => es.Name).ToListAsync(), "StatusId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,RoleId,EmploymentTypeId,StatusId,Phone,HireDate,Skills,Licenses,LicenseExpiration,WorkingHours,Availability,Note")] Employee employee)
    {
        try
        {
            if (ModelState.IsValid)
            {
                employee.UserId = Guid.NewGuid();
                employee.CreatedAt = DateTime.Now;
                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating employee: {ex.Message}";
        }

        ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Roles.OrderBy(r => r.Name).ToListAsync(), "RoleId", "Name");
        ViewBag.EmploymentTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmploymentTypes.OrderBy(et => et.Name).ToListAsync(), "TypeId", "Name");
        ViewBag.EmployeeStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmployeeStatuses.OrderBy(es => es.Name).ToListAsync(), "StatusId", "Name");
        return View(employee);
    }

    public async Task<IActionResult> Edit(Guid? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Roles.OrderBy(r => r.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.EmploymentTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmploymentTypes.OrderBy(et => et.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.EmployeeStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmployeeStatuses.OrderBy(es => es.Name).ToListAsync(), "([A-Za-z]*)Id", "Name");
            ViewBag.Page = page;
            return View(employee);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading employee: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("UserId,FirstName,LastName,Email,RoleId,EmploymentTypeId,StatusId,Phone,HireDate,Skills,Licenses,LicenseExpiration,WorkingHours,Availability,CreatedAt,Note")] Employee employee, int? page)
    {
        if (id != employee.UserId)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Employee updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.UserId))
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
            TempData["ErrorMessage"] = $"Error updating employee: {ex.Message}";
        }

        ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Roles.OrderBy(r => r.Name).ToListAsync(), "RoleId", "Name");
        ViewBag.EmploymentTypes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmploymentTypes.OrderBy(et => et.Name).ToListAsync(), "TypeId", "Name");
        ViewBag.EmployeeStatuses = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.EmployeeStatuses.OrderBy(es => es.Name).ToListAsync(), "StatusId", "Name");
        ViewBag.Page = page;
        return View(employee);
    }

    public async Task<IActionResult> Delete(Guid? id, int? page)
    {
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            var employee = await _context.Employees
                .Include(e => e.Role)
                .Include(e => e.EmploymentType)
                .Include(e => e.EmployeeStatus)
                .FirstOrDefaultAsync(m => m.UserId == id);

            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            return View(employee);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error loading employee: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, int? page)
    {
        try
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee deleted successfully.";
            }

            if (page.HasValue)
            {
                return RedirectToAction(nameof(Index), new { page = page.Value });
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting employee: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool EmployeeExists(Guid id)
    {
        return _context.Employees.Any(e => e.UserId == id);
    }
}

