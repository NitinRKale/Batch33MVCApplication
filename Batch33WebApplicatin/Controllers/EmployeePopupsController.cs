using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Batch33WebApplicatin.Models;

[AutoValidateAntiforgeryToken]
public class EmployeePopupsController : Controller
{
    private readonly DotNetBatch33DBContext _context;

    public EmployeePopupsController(DotNetBatch33DBContext context)
    {
        _context = context;
    }

    // List page
    public async Task<IActionResult> Index()
    {
        var employees = await _context.EmployeeMasters
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .AsNoTracking()
            .ToListAsync();

        return View(employees);
    }

    // Get single employee for edit
    [HttpGet]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var emp = await _context.EmployeeMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeId == id);

        if (emp == null) return NotFound();

        return Json(emp);
    }

    // Get dropdown data
    [HttpGet]
    public async Task<IActionResult> GetLookups()
    {
        var departments = await _context.DepartmentMasters
            .Select(d => new { d.DepartmentId, d.DepartmentName })
            .OrderBy(d => d.DepartmentName)
            .ToListAsync();

        var designations = await _context.DesignationMasters
            .Select(d => new { d.DesignationId, d.DesignationName })
            .OrderBy(d => d.DesignationName)
            .ToListAsync();

        return Json(new { departments, designations });
    }

    // Create
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] EmployeeMaster employee)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Where(kv => kv.Value!.Errors.Count > 0)
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );
            return Json(new { success = false, errors });
        }

        _context.EmployeeMasters.Add(employee);
        await _context.SaveChangesAsync();
        var created = await _context.EmployeeMasters
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .AsNoTracking()
            .FirstAsync(e => e.EmployeeId == employee.EmployeeId);

        return Json(new { success = true, employee = created });
    }

    // Edit
    [HttpPost]
    public async Task<IActionResult> Edit([FromForm] EmployeeMaster employee)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Where(kv => kv.Value!.Errors.Count > 0)
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );
            return Json(new { success = false, errors });
        }

        var exists = await _context.EmployeeMasters.AnyAsync(e => e.EmployeeId == employee.EmployeeId);
        if (!exists) return Json(new { success = false, message = "Employee not found." });

        _context.EmployeeMasters.Update(employee);
        await _context.SaveChangesAsync();

        var updated = await _context.EmployeeMasters
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .AsNoTracking()
            .FirstAsync(e => e.EmployeeId == employee.EmployeeId);

        return Json(new { success = true, employee = updated });
    }

    // Delete
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await _context.EmployeeMasters.FindAsync(id);
        if (emp == null) return Json(new { success = false, message = "Employee not found." });

        _context.EmployeeMasters.Remove(emp);
        await _context.SaveChangesAsync();
        return Json(new { success = true });
    }
}