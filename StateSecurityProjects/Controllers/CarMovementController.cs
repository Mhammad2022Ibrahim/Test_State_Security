using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StateSecurityProjects.Data;
using StateSecurityProjects.Filters;
using StateSecurityProjects.Models;

namespace StateSecurityProjects.Controllers;

[RequireLogin]
public class CarMovementController : Controller
{
    private readonly MovementCarsContext _context;

    public CarMovementController(MovementCarsContext context) => _context = context;


    public async Task<IActionResult> Index(string? numberCar, DateOnly? entranceDate, DateOnly? exitDate, int page = 1)
    {
        const int pageSize = 10;
        var query = _context.CarMovements.AsQueryable();
        if (!string.IsNullOrEmpty(numberCar)) query = query.Where(c => c.NumberCar == numberCar);
        if (entranceDate.HasValue) query = query.Where(c => c.EntranceDate == entranceDate.Value);
        if (exitDate.HasValue) query = query.Where(c => c.ExitDate == exitDate.Value);
        var totalRecords = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);
        ViewBag.SearchNumberCar = numberCar;
        ViewBag.SearchEntranceDate = entranceDate?.ToString("yyyy-MM-dd");
        ViewBag.SearchExitDate = exitDate?.ToString("yyyy-MM-dd");
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        var carMovements = await query
            .OrderByDescending(c => c.EntranceDate)
            .ThenByDescending(c => c.EntranceTime)
            .ThenByDescending(c => c.Serial)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return View(carMovements);
    }

    public IActionResult Create()
    {
        ViewBag.Role = HttpContext.Session.GetString("Role") ?? "user";
        ViewBag.Cars = _context.CarMovements
            .Select(c => new { c.NumberCar, c.TypeCar, c.ColorCar, c.DarkWindow, c.DriverFullName })
            .ToList()
            .GroupBy(c => c.NumberCar)
            .Select(g => g.Last())
            .OrderBy(c => c.NumberCar).ToList();
        ViewBag.TypeCars  = _context.CarMovements.Where(c => c.TypeCar != null).Select(c => c.TypeCar).Distinct().OrderBy(x => x).ToList();
        ViewBag.ColorCars = _context.CarMovements.Where(c => c.ColorCar != null).Select(c => c.ColorCar).Distinct().OrderBy(x => x).ToList();
        ViewBag.Drivers   = _context.CarMovements.Where(c => c.DriverFullName != null).Select(c => c.DriverFullName).Distinct().OrderBy(x => x).ToList();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarMovement car)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Role = HttpContext.Session.GetString("Role") ?? "user";
            ViewBag.Cars = _context.CarMovements
                .Select(c => new { c.NumberCar, c.TypeCar, c.ColorCar, c.DarkWindow, c.DriverFullName })
                .ToList()
                .GroupBy(c => c.NumberCar)
                .Select(g => g.Last())
                .OrderBy(c => c.NumberCar).ToList();
            ViewBag.TypeCars  = _context.CarMovements.Where(c => c.TypeCar != null).Select(c => c.TypeCar).Distinct().OrderBy(x => x).ToList();
            ViewBag.ColorCars = _context.CarMovements.Where(c => c.ColorCar != null).Select(c => c.ColorCar).Distinct().OrderBy(x => x).ToList();
            ViewBag.Drivers   = _context.CarMovements.Where(c => c.DriverFullName != null).Select(c => c.DriverFullName).Distinct().OrderBy(x => x).ToList();
            return View(car);
        }
        car.NumberCar = car.NumberCar.Trim().ToUpperInvariant();
        car.TypeCar = car.TypeCar?.Trim();
        car.ColorCar = car.ColorCar?.Trim();
        car.DriverFullName = car.DriverFullName?.Trim();
        car.UUser = HttpContext.Session.GetString("Username") ?? "system";
        car.UDate = DateOnly.FromDateTime(DateTime.Now);
        _context.CarMovements.Add(car);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "admin" && role != "secretary") return Forbid();
        var car = await _context.CarMovements.FindAsync(id);
        if (car == null) return NotFound();
        return View(car);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarMovement car)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "admin" && role != "secretary") return Forbid();
        if (id != car.Serial) return NotFound();
        if (!ModelState.IsValid) return View(car);
        var existing = await _context.CarMovements.FindAsync(id);
        if (existing == null) return NotFound();
        existing.EntranceDate = car.EntranceDate;
        existing.EntranceTime = car.EntranceTime;
        existing.NumberCar = car.NumberCar.Trim().ToUpperInvariant();
        existing.TypeCar = car.TypeCar?.Trim();
        existing.ColorCar = car.ColorCar?.Trim();
        existing.DarkWindow = car.DarkWindow;
        existing.DriverFullName = car.DriverFullName?.Trim();
        existing.ExitDate = car.ExitDate;
        existing.ExitTime = car.ExitTime;
        existing.MUser = HttpContext.Session.GetString("Username");
        existing.MDate = DateOnly.FromDateTime(DateTime.Now);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (HttpContext.Session.GetString("Role") != "admin") return Forbid();
        var car = await _context.CarMovements.FindAsync(id);
        if (car == null) return NotFound();
        return View(car);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (HttpContext.Session.GetString("Role") != "admin") return Forbid();
        var car = await _context.CarMovements.FindAsync(id);
        if (car != null) _context.CarMovements.Remove(car);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var car = await _context.CarMovements.FindAsync(id);
        if (car == null) return NotFound();
        return View(car);
    }
}
