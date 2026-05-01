using ImtahanProqrami.Data;
using ImtahanProqrami.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProqrami.Controllers;

public class ExamsController : Controller
{
    private readonly ApplicationDbContext _db;

    public ExamsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? subjectCode, int? studentNumber, DateTime? from, DateTime? to)
    {
        var query = _db.Exams
            .Include(e => e.Subject)
            .Include(e => e.Student)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(subjectCode))
            query = query.Where(e => e.SubjectCode == subjectCode);

        if (studentNumber.HasValue)
            query = query.Where(e => e.StudentNumber == studentNumber.Value);

        if (from.HasValue)
            query = query.Where(e => e.ExamDate >= from.Value);

        if (to.HasValue)
            query = query.Where(e => e.ExamDate <= to.Value);

        ViewData["SubjectCode"] = subjectCode;
        ViewData["StudentNumber"] = studentNumber;
        ViewData["From"] = from?.ToString("yyyy-MM-dd");
        ViewData["To"] = to?.ToString("yyyy-MM-dd");

        await PopulateFiltersAsync(subjectCode, studentNumber);

        var list = await query.OrderByDescending(e => e.ExamDate).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var exam = await _db.Exams
            .Include(e => e.Subject)
            .Include(e => e.Student)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam is null) return NotFound();

        return View(exam);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateLookupsAsync();
        return View(new Exam { ExamDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Exam exam)
    {
        await ValidateExamReferencesAsync(exam);

        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(exam.SubjectCode, exam.StudentNumber);
            return View(exam);
        }

        _db.Exams.Add(exam);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Bu şagirdin həmin gün bu dərsdən imtahanı artıq qeydiyyatdadır.");
            await PopulateLookupsAsync(exam.SubjectCode, exam.StudentNumber);
            return View(exam);
        }

        TempData["Success"] = "İmtahan qeydə alındı.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var exam = await _db.Exams.FindAsync(id);
        if (exam is null) return NotFound();

        await PopulateLookupsAsync(exam.SubjectCode, exam.StudentNumber);
        return View(exam);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Exam exam)
    {
        if (id != exam.Id) return NotFound();

        await ValidateExamReferencesAsync(exam);

        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(exam.SubjectCode, exam.StudentNumber);
            return View(exam);
        }

        try
        {
            _db.Update(exam);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Exams.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Bu şagirdin həmin gün bu dərsdən imtahanı artıq qeydiyyatdadır.");
            await PopulateLookupsAsync(exam.SubjectCode, exam.StudentNumber);
            return View(exam);
        }

        TempData["Success"] = "İmtahan yeniləndi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var exam = await _db.Exams
            .Include(e => e.Subject)
            .Include(e => e.Student)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam is null) return NotFound();

        return View(exam);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exam = await _db.Exams.FindAsync(id);
        if (exam is not null)
        {
            _db.Exams.Remove(exam);
            await _db.SaveChangesAsync();
            TempData["Success"] = "İmtahan silindi.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateExamReferencesAsync(Exam exam)
    {
        if (!string.IsNullOrEmpty(exam.SubjectCode) &&
            !await _db.Subjects.AnyAsync(s => s.Code == exam.SubjectCode))
        {
            ModelState.AddModelError(nameof(Exam.SubjectCode), "Seçilən dərs tapılmadı.");
        }

        if (exam.StudentNumber > 0 &&
            !await _db.Students.AnyAsync(s => s.Number == exam.StudentNumber))
        {
            ModelState.AddModelError(nameof(Exam.StudentNumber), "Seçilən şagird tapılmadı.");
        }
    }

    private async Task PopulateLookupsAsync(string? subjectCode = null, int? studentNumber = null)
    {
        var subjects = await _db.Subjects
            .OrderBy(s => s.Code)
            .Select(s => new { s.Code, Display = s.Code + " - " + s.Name })
            .ToListAsync();

        var students = await _db.Students
            .OrderBy(s => s.Number)
            .Select(s => new { s.Number, Display = s.Number + " - " + s.FirstName + " " + s.LastName })
            .ToListAsync();

        ViewBag.Subjects = new SelectList(subjects, "Code", "Display", subjectCode);
        ViewBag.Students = new SelectList(students, "Number", "Display", studentNumber);
    }

    private async Task PopulateFiltersAsync(string? subjectCode, int? studentNumber)
    {
        var subjects = await _db.Subjects
            .OrderBy(s => s.Code)
            .Select(s => new { s.Code, Display = s.Code + " - " + s.Name })
            .ToListAsync();

        var students = await _db.Students
            .OrderBy(s => s.Number)
            .Select(s => new { s.Number, Display = s.Number + " - " + s.FirstName + " " + s.LastName })
            .ToListAsync();

        ViewBag.SubjectFilter = new SelectList(subjects, "Code", "Display", subjectCode);
        ViewBag.StudentFilter = new SelectList(students, "Number", "Display", studentNumber);
    }
}
