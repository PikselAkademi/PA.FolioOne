using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ServicesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ServicesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(Guid? categoryId)
        {
            if (categoryId is null)
            {
                var services = await _context.Services
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .OrderBy(x => x.Order)
                    .ToListAsync();

                return View(services);
            }

            var model = await _context.Services
                .AsNoTracking()
                .Include(x => x.Category)
                .Where(x => x.CategoryId == categoryId)
                .OrderBy(x => x.Order)
                .ToListAsync();

            ViewData["CategoryId"] = categoryId;

            return View(model);
        }

        public IActionResult Create(Guid categoryId)
        {
            ViewData["CategoryId"] = categoryId;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid categoryId, Service model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = categoryId;
                return View(model);
            }

            model.Id = Guid.NewGuid();
            model.CategoryId = categoryId;

            var maxOrder = await _context.Services
                .Where(x => x.CategoryId == categoryId)
                .MaxAsync(x => (byte?)x.Order) ?? 0;

            model.Order = (byte)(maxOrder + 1);
            model.Category = null;
            model.Detail = null;
            model.Benefits = null;
            model.Timelines = null;
            model.Messages = null;
            await _context.Services.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { categoryId = categoryId });
        }

        public async Task<IActionResult> Update(Guid categoryId, Guid id)
        {
            var model = await _context.Services.FindAsync(id);
            if (model is null)
                return RedirectToAction(nameof(Index), new { categoryId = categoryId });

            ViewData["CategoryId"] = model.CategoryId;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid categoryId, Guid id, Service model)
        {
            model.Id = id;
            model.CategoryId = categoryId;

            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = categoryId;
                return View(model);
            }

            model.Category = null;
            model.Detail = null;
            model.Benefits = null;
            model.Timelines = null;
            model.Messages = null;
            _context.Services.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { categoryId = categoryId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.Services.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            var items = await _context.Services
                .Where(x => x.CategoryId == model.CategoryId && x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            _context.Services.UpdateRange(items);
            _context.Services.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.Services.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var previous = await _context.Services
                .Where(x => x.CategoryId == model.CategoryId && x.Order < model.Order)
                .OrderByDescending(x => x.Order)
                .FirstOrDefaultAsync();

            if (previous is null)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var currentOrder = model.Order;
            model.Order = previous.Order;
            previous.Order = currentOrder;
            _context.Services.Update(model);
            _context.Services.Update(previous);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.Services.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var next = await _context.Services
                .Where(x => x.CategoryId == model.CategoryId && x.Order > model.Order)
                .OrderBy(x => x.Order)
                .FirstOrDefaultAsync();

            if (next is null)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var currentOrder = model.Order;
            model.Order = next.Order;
            next.Order = currentOrder;
            _context.Services.Update(next);
            _context.Services.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
