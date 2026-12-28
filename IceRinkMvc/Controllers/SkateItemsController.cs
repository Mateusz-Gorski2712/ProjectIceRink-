using IceRinkMvc.Data;
using IceRinkMvc.Models;
using IceRinkMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IceRinkMvc.Controllers;

public class SkateItemsController: Controller
{
    private readonly IceRinkDbContext _context;

    public SkateItemsController(IceRinkDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.SkateItems.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.Code.Contains(term) ||
                x.Category.Contains(term) ||
                x.Size.Contains(term));
        }
        var items = await query
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Size)
            .ToListAsync();

        ViewData["Search"] = search;
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var item = await _context.SkateItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item is null) return NotFound();

        return View(item);
    }

    public IActionResult Create()
    {
        return View(new SkateItemFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SkateItemFormViewModel vm)
    {
        if (vm.AvailableQty > vm.TotalQty)
        {
            ModelState.AddModelError(nameof(vm.AvailableQty), "Dostępna ilość nie może przekraczać łącznej.");
        }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var entity = new SkateItem
        {
            Code = vm.Code.Trim(),
            Category = vm.Category.Trim(),
            Size = vm.Size.Trim(),
            HourlyRate = vm.HourlyRate,
            TotalQty = vm.TotalQty,
            AvailableQty = vm.AvailableQty
        };

        try
        {
            _context.SkateItems.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Nie udało się zapisać pozycji sprawdź dane).");
            return View(vm);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var item = await _context.SkateItems.FindAsync(id);
        if (item is null) return NotFound();

        var vm = new SkateItemFormViewModel
        {
            Id = item.Id,
            Code = item.Code,
            Category = item.Category,
            Size = item.Size,
            HourlyRate = item.HourlyRate,
            TotalQty = item.TotalQty,
            AvailableQty = item.AvailableQty
        };

        return View(vm);
    }

     [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SkateItemFormViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        if (vm.AvailableQty > vm.TotalQty)
        {
            ModelState.AddModelError(nameof(vm.AvailableQty), "Dostępna ilość nie może przekraczać łącznej.");
        }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var item = await _context.SkateItems.FindAsync(id);
        if (item is null) return NotFound();

        item.Code = vm.Code.Trim();
        item.Category = vm.Category.Trim();
        item.Size = vm.Size.Trim();
        item.HourlyRate = vm.HourlyRate;
        item.TotalQty = vm.TotalQty;
        item.AvailableQty = vm.AvailableQty;

        try
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Nie udało się zaktualizować pozycji.");
            return View(vm);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var item = await _context.SkateItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item is null) return NotFound();

        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.SkateItems.FindAsync(id);
        if (item is null) return NotFound();

        try
        {
            _context.SkateItems.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nie można usunąć sprzętu bo jest powiązany z wypożyczeniami.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}
