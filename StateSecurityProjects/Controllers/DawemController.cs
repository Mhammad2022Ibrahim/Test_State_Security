using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StateSecurityProjects.Data;
using StateSecurityProjects.Filters;
using StateSecurityProjects.Models;

namespace StateSecurityProjects.Controllers;

[RequireLogin]
public class DawemController : Controller
{
    private readonly DawemContext _context;

    public DawemController(DawemContext context) => _context = context;

    public async Task<IActionResult> Index(int? code, DateOnly? dayDate, int page = 1)
    {
        const int pageSize = 10;
        var query = _context.Dawems.Include(d => d.DawemRank).AsQueryable();
        if (code.HasValue) query = query.Where(d => d.Code == code.Value);
        if (dayDate.HasValue) query = query.Where(d => d.DayDate == dayDate.Value);
        var totalRecords = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);
        ViewBag.SearchCode = code;
        ViewBag.SearchDayDate = dayDate?.ToString("yyyy-MM-dd");
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        var dawems = await query
            .OrderByDescending(d => d.DayDate)
            .ThenByDescending(d => d.Serial)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return View(dawems);
    }

    [HttpGet]
    public async Task<IActionResult> Create()// called when user navigates to /Dawem/Create
    {
        ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName");
        ViewBag.Role = HttpContext.Session.GetString("Role") ?? "user";
        ViewBag.Employees = await _context.Dawems
            .Select(d => new { d.Code, d.FirstName, d.LastName, d.Retba, d.Department })
            .ToListAsync();
        ViewBag.Employees = ((IEnumerable<dynamic>)ViewBag.Employees)
            .GroupBy(d => (int)d.Code)
            .Select(g => g.Last())
            .OrderBy(d => (int)d.Code)
            .ToList();
        ViewBag.Departments = await _context.Dawems.Select(d => d.Department).Distinct().OrderBy(x => x).ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Dawem dawem)// called when user submits the form
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName", dawem.Retba);
            ViewBag.Role = HttpContext.Session.GetString("Role") ?? "user";
            ViewBag.Employees = await _context.Dawems
                .Select(d => new { d.Code, d.FirstName, d.LastName, d.Retba, d.Department })
                .ToListAsync();
            ViewBag.Employees = ((IEnumerable<dynamic>)ViewBag.Employees)
                .GroupBy(d => (int)d.Code)
                .Select(g => g.Last())
                .OrderBy(d => (int)d.Code)
                .ToList();
            ViewBag.Departments = await _context.Dawems.Select(d => d.Department).Distinct().OrderBy(x => x).ToListAsync();
            return View(dawem);
        }
        dawem.Department = dawem.Department.Trim();
        dawem.FirstName = dawem.FirstName.Trim();
        dawem.LastName = dawem.LastName.Trim();
        dawem.UUser = HttpContext.Session.GetString("Username") ?? "system";
        dawem.UDate = DateOnly.FromDateTime(DateTime.Now);
        _context.Dawems.Add(dawem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var dawem = await _context.Dawems.Include(d => d.DawemRank).FirstOrDefaultAsync(d => d.Serial == id);
        if (dawem == null) return NotFound();
        return View(dawem);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "admin" && role != "secretary") return Forbid();
        var dawem = await _context.Dawems.FirstOrDefaultAsync(d => d.Serial == id);
        if (dawem == null) return NotFound();
        ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName", dawem.Retba);
        ViewBag.Departments = await _context.Dawems.Select(d => d.Department).Distinct().OrderBy(x => x).ToListAsync();
        return View(dawem);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Dawem dawem)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "admin" && role != "secretary") return Forbid();
        if (id != dawem.Serial) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName", dawem.Retba);
            ViewBag.Departments = await _context.Dawems.Select(d => d.Department).Distinct().OrderBy(x => x).ToListAsync();
            return View(dawem);
        }
        var existing = await _context.Dawems.FindAsync(id);
        if (existing == null) return NotFound();
        existing.DayDate = dawem.DayDate;
        existing.Department = dawem.Department.Trim();
        existing.FirstName = dawem.FirstName.Trim();
        existing.LastName = dawem.LastName.Trim();
        existing.Code = dawem.Code;
        existing.Retba = dawem.Retba;
        existing.Status = dawem.Status;
        existing.MUser = HttpContext.Session.GetString("Username");
        existing.MDate = DateOnly.FromDateTime(DateTime.Now);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (HttpContext.Session.GetString("Role") != "admin") return Forbid();
        var dawem = await _context.Dawems.Include(d => d.DawemRank).FirstOrDefaultAsync(d => d.Serial == id);
        if (dawem == null) return NotFound();
        return View(dawem);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (HttpContext.Session.GetString("Role") != "admin") return Forbid();
        var dawem = await _context.Dawems.FindAsync(id);
        if (dawem != null) _context.Dawems.Remove(dawem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
