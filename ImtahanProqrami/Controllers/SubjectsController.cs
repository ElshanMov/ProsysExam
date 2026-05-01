using ImtahanProqrami.Data;
using ImtahanProqrami.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProqrami.Controllers;

public class SubjectsController : Controller
{
    private readonly ApplicationDbContext _db;

    public SubjectsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Subjects.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.Code.Contains(term) || s.Name.Contains(term));
        }

        ViewData["Search"] = search;
        var list = await query.OrderBy(s => s.Code).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Details(string? id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var subject = await _db.Subjects
            .Include(s => s.Exams)
            .ThenInclude(e => e.Student)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code == id);

        if (subject is null) return NotFound();

        return View(subject);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Subject subject)
    {
        if (!ModelState.IsValid) return View(subject);

        subject.Code = subject.Code.ToUpperInvariant();

        if (await _db.Subjects.AnyAsync(s => s.Code == subject.Code))
        {
            ModelState.AddModelError(nameof(Subject.Code), "Bu kod ilə dərs artıq mövcuddur.");
            return View(subject);
        }

        _db.Subjects.Add(subject);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Dərs əlavə olundu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string? id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var subject = await _db.Subjects.FindAsync(id);
        if (subject is null) return NotFound();

        return View(subject);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Subject subject)
    {
        if (id != subject.Code) return NotFound();
        if (!ModelState.IsValid) return View(subject);

        try
        {
            _db.Update(subject);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Subjects.AnyAsync(s => s.Code == id)) return NotFound();
            throw;
        }

        TempData["Success"] = "Dərs yeniləndi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string? id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var subject = await _db.Subjects.AsNoTracking().FirstOrDefaultAsync(s => s.Code == id);
        if (subject is null) return NotFound();

        return View(subject);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var subject = await _db.Subjects.FindAsync(id);
        if (subject is null) return RedirectToAction(nameof(Index));

        if (await _db.Exams.AnyAsync(e => e.SubjectCode == id))
        {
            TempData["Error"] = "Bu dərsə bağlı imtahanlar var, əvvəlcə onları silin.";
            return RedirectToAction(nameof(Index));
        }

        _db.Subjects.Remove(subject);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Dərs silindi.";
        return RedirectToAction(nameof(Index));
    }
}
