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

    public async Task<IActionResult> Index() =>
        View(await _context.CarMovements.ToListAsync());

    public IActionResult Create()
    {
        ViewBag.Role = HttpContext.Session.GetString("Role") ?? "user";
        ViewBag.Cars = _context.CarMovements
            .GroupBy(c => c.NumberCar)
            .Select(g => g.OrderByDescending(c => c.Serial).First())
            .Select(c => new { c.NumberCar, c.TypeCar, c.ColorCar, c.DarkWindow, c.DriverFullName })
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
                .GroupBy(c => c.NumberCar)
                .Select(g => g.OrderByDescending(c => c.Serial).First())
                .Select(c => new { c.NumberCar, c.TypeCar, c.ColorCar, c.DarkWindow, c.DriverFullName })
                .OrderBy(c => c.NumberCar).ToList();
            ViewBag.TypeCars  = _context.CarMovements.Where(c => c.TypeCar != null).Select(c => c.TypeCar).Distinct().OrderBy(x => x).ToList();
            ViewBag.ColorCars = _context.CarMovements.Where(c => c.ColorCar != null).Select(c => c.ColorCar).Distinct().OrderBy(x => x).ToList();
            ViewBag.Drivers   = _context.CarMovements.Where(c => c.DriverFullName != null).Select(c => c.DriverFullName).Distinct().OrderBy(x => x).ToList();
            return View(car);
        }
        car.UUser = HttpContext.Session.GetString("Username") ?? "system";
        car.UDate = DateOnly.FromDateTime(DateTime.Now);
        _context.CarMovements.Add(car);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var car = await _context.CarMovements.FindAsync(id);
        if (car == null) return NotFound();
        return View(car);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarMovement car)
    {
        if (id != car.Serial) return NotFound();
        if (!ModelState.IsValid) return View(car);
        car.MUser = HttpContext.Session.GetString("Username") ?? "system";
        car.MDate = DateOnly.FromDateTime(DateTime.Now);
        _context.CarMovements.Update(car);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var car = await _context.CarMovements.FindAsync(id);
        if (car == null) return NotFound();
        return View(car);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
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
