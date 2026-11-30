using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPaanel")]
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

            var maxOrder = await _context.SkillCards.MaxAsync(x => x.Order);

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
    }
}
