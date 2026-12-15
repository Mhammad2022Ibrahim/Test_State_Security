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
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Dawem dawem)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Ranks = new SelectList(await _context.DawemRanks.OrderBy(r => r.RankId).ToListAsync(), "RankId", "RankName", dawem.Retba);
            return View(dawem);
        }
        dawem.UUser = "system";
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
}