using ImtahanProqrami.Data;
using ImtahanProqrami.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProqrami.Controllers;

public class StudentsController : Controller
{
    private readonly ApplicationDbContext _db;

    public StudentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, int? sinif)
    {
        var query = _db.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.FirstName.Contains(term) || s.LastName.Contains(term));
        }

        if (sinif.HasValue)
        {
            query = query.Where(s => s.Class == sinif.Value);
        }

        ViewData["Search"] = search;
        ViewData["Sinif"] = sinif;

        var list = await query.OrderBy(s => s.Number).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var student = await _db.Students
            .Include(s => s.Exams)
            .ThenInclude(e => e.Subject)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Number == id);

        if (student is null) return NotFound();

        return View(student);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (!ModelState.IsValid) return View(student);

        if (await _db.Students.AnyAsync(s => s.Number == student.Number))
        {
            ModelState.AddModelError(nameof(Student.Number), "Bu nömrə ilə şagird artıq mövcuddur.");
            return View(student);
        }

        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Şagird əlavə olundu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var student = await _db.Students.FindAsync(id);
        if (student is null) return NotFound();

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Number) return NotFound();
        if (!ModelState.IsValid) return View(student);

        try
        {
            _db.Update(student);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Students.AnyAsync(s => s.Number == id)) return NotFound();
            throw;
        }

        TempData["Success"] = "Şagird yeniləndi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var student = await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Number == id);
        if (student is null) return NotFound();

        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) return RedirectToAction(nameof(Index));

        if (await _db.Exams.AnyAsync(e => e.StudentNumber == id))
        {
            TempData["Error"] = "Bu şagirdə bağlı imtahanlar var, əvvəlcə onları silin.";
            return RedirectToAction(nameof(Index));
        }

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Şagird silindi.";
        return RedirectToAction(nameof(Index));
    }
}
