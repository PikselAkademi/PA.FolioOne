using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class SkillCardsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public SkillCardsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.SkillCards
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
        public async Task<IActionResult> Create(SkillCard model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();

            var maxOrder = await _context.SkillCards.MaxAsync(x => (byte?)x.Order) ?? 0;

            model.Order = (byte)(maxOrder + 1);

            await _context.SkillCards.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var model = await _context.SkillCards.FindAsync(id);

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, SkillCard model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.SkillCards.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.SkillCards.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            var items = await _context.SkillCards
                .Where(x => x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            _context.SkillCards.UpdateRange(items);
            _context.SkillCards.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.SkillCards.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            if (model.Order == 1)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var pre = await _context.SkillCards
                .Where(x => x.Order == model.Order - 1)
                .FirstOrDefaultAsync();

            model.Order--;
            pre!.Order++;
            _context.SkillCards.Update(model);
            _context.SkillCards.Update(pre);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.SkillCards.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var max = await _context.SkillCards.MaxAsync(x => x.Order);
            if (model.Order == max)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var next = await _context.SkillCards
                .Where(x => x.Order == model.Order + 1)
                .FirstOrDefaultAsync();

            next!.Order--;
            model.Order++;
            _context.SkillCards.Update(next);
            _context.SkillCards.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
