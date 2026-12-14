using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecallFinder.Data;
using RecallFinder.Models;

namespace RecallFinder.Controllers;

// Lets employees search the recall notices and view one in detail
public class NoticesController : Controller
{
    private readonly AppDbContext _db;

    public NoticesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Notices?keyword=pump&recallClass=1&productCode=FRN
    public async Task<IActionResult> Index(string? keyword, int? recallClass, string? productCode)
    {
        var model = new NoticeSearchViewModel
        {
            Keyword = keyword?.Trim(),
            RecallClass = recallClass,
            ProductCode = productCode,
            ProductCodeOptions = await GetProductCodeOptions()
        };

        model.HasSearched = !string.IsNullOrEmpty(model.Keyword)
            || recallClass.HasValue
            || !string.IsNullOrEmpty(productCode);

        // Nothing to search for yet, so just show the empty form
        if (!model.HasSearched)
        {
            return View(model);
        }

        var query = _db.Notices.AsQueryable();

        // Keyword matches trade name, description, firm, recall reason or recall number
        if (!string.IsNullOrEmpty(model.Keyword))
        {
            var word = model.Keyword.ToLower();
            query = query.Where(n =>
                (n.TradeName != null && n.TradeName.ToLower().Contains(word))
                || n.ProductDescription.ToLower().Contains(word)
                || n.FirmName.ToLower().Contains(word)
                || n.RecallReason.ToLower().Contains(word)
                || n.RecallNumber.ToLower().Contains(word)
                || n.ProductCodeName.ToLower().Contains(word));
        }

        if (recallClass.HasValue)
        {
            query = query.Where(n => n.RecallClass == recallClass.Value);
        }

        if (!string.IsNullOrEmpty(productCode))
        {
            query = query.Where(n => n.ProductCode == productCode);
        }

        // Count everything, but only send the newest results to the page
        model.TotalMatches = await query.CountAsync();
        model.Results = await query
            .OrderByDescending(n => n.ClassificationDate)
            .Take(NoticeSearchViewModel.MaxResults)
            .ToListAsync();

        return View(model);
    }

    // GET: /Notices/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var notice = await _db.Notices
            .Include(n => n.Findings)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notice == null)
        {
            return NotFound();
        }

        return View(notice);
    }

    // Shown for 404 Not Found and other errors, and for unexpected errors outside development
    public IActionResult Error(int? code)
    {
        ViewBag.Code = code;
        return View();
    }

    // Builds the product type dropdown, e.g. "FRN - Pump, Infusion"
    private async Task<List<SelectListItem>> GetProductCodeOptions()
    {
        var codes = await _db.Notices
            .Select(n => new { n.ProductCode, n.ProductCodeName })
            .Distinct()
            .OrderBy(c => c.ProductCodeName)
            .ToListAsync();

        return codes
            .Select(c => new SelectListItem($"{c.ProductCode} - {c.ProductCodeName}", c.ProductCode))
            .ToList();
    }
}
