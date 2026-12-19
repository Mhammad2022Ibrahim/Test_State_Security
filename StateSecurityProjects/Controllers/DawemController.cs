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

    public async Task<IActionResult> Index() =>
        View(await _context.Dawems.Include(d => d.DawemRank).ToListAsync());

    public async Task<IActionResult> Create()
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
    public async Task<IActionResult> Create(Dawem dawem)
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
        var dawem = await _context.Dawems.FindAsync(id);
        if (dawem == null) return NotFound();
        ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName", dawem.Retba);
        ViewBag.Departments = await _context.Dawems.Select(d => d.Department).Distinct().OrderBy(x => x).ToListAsync();
        return View(dawem);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Dawem dawem)
    {
        if (id != dawem.Serial) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName", dawem.Retba);
            ViewBag.Departments = await _context.Dawems.Select(d => d.Department).Distinct().OrderBy(x => x).ToListAsync();
            return View(dawem);
        }
        dawem.MUser = HttpContext.Session.GetString("Username") ?? "system";
        dawem.MDate = DateOnly.FromDateTime(DateTime.Now);
        _context.Dawems.Update(dawem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var dawem = await _context.Dawems.Include(d => d.DawemRank).FirstOrDefaultAsync(d => d.Serial == id);
        if (dawem == null) return NotFound();
        return View(dawem);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dawem = await _context.Dawems.FindAsync(id);
        if (dawem != null) _context.Dawems.Remove(dawem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
