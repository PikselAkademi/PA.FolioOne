using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class AboutBadgesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public AboutBadgesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.AboutBadges
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .ToListAsync();

            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AboutBadge model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();

            var maxOrder = await _context.AboutBadges.MaxAsync(x => (byte?)x.Order) ?? 0;

            model.Order = (byte)(maxOrder + 1);

            await _context.AboutBadges.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var model = await _context.AboutBadges.FindAsync(id);

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, AboutBadge model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.AboutBadges.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.AboutBadges.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            var items = await _context.AboutBadges
                .Where(x => x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            _context.AboutBadges.UpdateRange(items);
            _context.AboutBadges.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.AboutBadges.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            if (model.Order == 1)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var pre = await _context.AboutBadges
                .Where(x => x.Order == model.Order - 1)
                .FirstOrDefaultAsync();

            model.Order--;
            pre!.Order++;
            _context.AboutBadges.Update(model);
            _context.AboutBadges.Update(pre);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.AboutBadges.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var max = await _context.AboutBadges.MaxAsync(x => x.Order);
            if (model.Order == max)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var next = await _context.AboutBadges
                .Where(x => x.Order == model.Order + 1)
                .FirstOrDefaultAsync();

            next!.Order--;
            model.Order++;
            _context.AboutBadges.Update(next);
            _context.AboutBadges.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
