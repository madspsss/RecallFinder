using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallFinder.Data;
using RecallFinder.Models;

namespace RecallFinder.Controllers;

// Lets employees save notices as findings for a risk review, then view, edit and delete them
public class FindingsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<FindingsController> _logger;

    public FindingsController(AppDbContext db, ILogger<FindingsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // GET: /Findings?review=Infusion%20pumps%20Q1
    public async Task<IActionResult> Index(string? review)
    {
        var query = _db.Findings.Include(f => f.Notice).AsQueryable();

        if (!string.IsNullOrEmpty(review))
        {
            query = query.Where(f => f.ReviewName == review);
        }

        ViewBag.Review = review;
        ViewBag.ReviewNames = await GetReviewNames();

        var findings = await query
            .OrderBy(f => f.ReviewName)
            .ThenByDescending(f => f.CreatedAt)
            .ToListAsync();

        return View(findings);
    }

    // GET: /Findings/Create?noticeId=5
    public async Task<IActionResult> Create(int? noticeId)
    {
        var notice = noticeId == null ? null : await _db.Notices.FindAsync(noticeId);
        if (notice == null)
        {
            return NotFound();
        }

        ViewBag.Notice = notice;
        ViewBag.ReviewNames = await GetReviewNames();
        return View(new Finding { NoticeId = notice.Id });
    }

    // POST: /Findings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ReviewName,Comment,NoticeId")] Finding finding)
    {
        var notice = await _db.Notices.FindAsync(finding.NoticeId);
        if (notice == null)
        {
            return NotFound();
        }

        // Stop the same notice being saved twice in the same review
        if (ModelState.IsValid)
        {
            finding.ReviewName = await MatchExistingReviewName(finding.ReviewName);
            var reviewName = finding.ReviewName;
            bool alreadySaved = await _db.Findings.AnyAsync(f =>
                f.NoticeId == finding.NoticeId && f.ReviewName == reviewName);
            if (alreadySaved)
            {
                ModelState.AddModelError(nameof(Finding.ReviewName), "This notice is already saved in that review");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Notice = notice;
            ViewBag.ReviewNames = await GetReviewNames();
            return View(finding);
        }

        finding.ReviewName = finding.ReviewName.Trim();
        finding.Comment = finding.Comment.Trim();
        finding.CreatedAt = DateTime.Now;

        try
        {
            _db.Findings.Add(finding);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not save finding for notice {NoticeId}", finding.NoticeId);
            ModelState.AddModelError("", "The finding could not be saved. Please try again.");
            ViewBag.Notice = notice;
            ViewBag.ReviewNames = await GetReviewNames();
            return View(finding);
        }

        TempData["Message"] = $"Saved {notice.RecallNumber} to \"{finding.ReviewName}\"";
        return RedirectToAction(nameof(Index), new { review = finding.ReviewName });
    }

    // GET: /Findings/Edit/3
    public async Task<IActionResult> Edit(int? id)
    {
        var finding = await FindWithNotice(id);
        if (finding == null)
        {
            return NotFound();
        }

        ViewBag.ReviewNames = await GetReviewNames();
        return View(finding);
    }

    // POST: /Findings/Edit/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ReviewName,Comment")] Finding input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        var finding = await FindWithNotice(id);
        if (finding == null)
        {
            return NotFound();
        }

        // NoticeId is not posted from the form, so ignore its validation
        ModelState.Remove(nameof(Finding.NoticeId));
        if (!ModelState.IsValid)
        {
            input.Notice = finding.Notice;
            input.NoticeId = finding.NoticeId;
            ViewBag.ReviewNames = await GetReviewNames();
            return View(input);
        }

        // Only the review name and comment can change
        finding.ReviewName = await MatchExistingReviewName(input.ReviewName);
        finding.Comment = input.Comment.Trim();
        finding.UpdatedAt = DateTime.Now;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not update finding {FindingId}", id);
            ModelState.AddModelError("", "The changes could not be saved. Please try again.");
            ViewBag.ReviewNames = await GetReviewNames();
            return View(finding);
        }

        TempData["Message"] = "Finding updated";
        return RedirectToAction(nameof(Index), new { review = finding.ReviewName });
    }

    // GET: /Findings/Delete/3
    public async Task<IActionResult> Delete(int? id)
    {
        var finding = await FindWithNotice(id);
        if (finding == null)
        {
            return NotFound();
        }

        return View(finding);
    }

    // POST: /Findings/Delete/3
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var finding = await _db.Findings.FindAsync(id);
        if (finding != null)
        {
            _db.Findings.Remove(finding);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Finding deleted";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<Finding?> FindWithNotice(int? id)
    {
        if (id == null)
        {
            return null;
        }

        return await _db.Findings
            .Include(f => f.Notice)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    // Reuses an existing review name if it only differs in upper/lower case,
    // so "infusion pumps review" joins "Infusion pumps review" instead of making a new review
    private async Task<string> MatchExistingReviewName(string name)
    {
        var trimmed = name.Trim();
        var lower = trimmed.ToLower();
        var existing = await _db.Findings
            .Where(f => f.ReviewName.ToLower() == lower)
            .Select(f => f.ReviewName)
            .FirstOrDefaultAsync();
        return existing ?? trimmed;
    }

    // Review names already used, for the review filter and suggestions
    private async Task<List<string>> GetReviewNames()
    {
        return await _db.Findings
            .Select(f => f.ReviewName)
            .Distinct()
            .OrderBy(r => r)
            .ToListAsync();
    }
}
