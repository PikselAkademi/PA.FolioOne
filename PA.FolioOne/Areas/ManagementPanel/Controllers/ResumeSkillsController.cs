using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ResumeSkillsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ResumeSkillsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(Guid categoryId)
        {
            var model = await _context.ResumeSkills
                .AsNoTracking()
                .Where(x => x.CategoryId == categoryId)
                .OrderBy(x => x.Order)
                .ToListAsync();

            ViewData["CategoryId"] = categoryId;

            return View(model);
        }

        public async Task<IActionResult> Create(Guid categoryId)
        {
            ViewData["CategoryId"] = categoryId;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid categoryId, ResumeSkill model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = categoryId;
                return View(model);
            }
            model.Id = Guid.NewGuid();
            model.CategoryId = categoryId;
            var maxOrder = await _context.ResumeSkills
                .AsNoTracking()
                .Where(x => x.CategoryId == categoryId)
                .MaxAsync(x => x.Order);

            model.Order = (byte)(maxOrder + 1);
            await _context.ResumeSkills.AddAsync(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { categoryId = categoryId });
        }

        public async Task<IActionResult> Update(Guid categoryId, Guid skillId)
        {
            var model = await _context.ResumeSkills.FindAsync(skillId);
            if (model is null)
                return RedirectToAction(nameof(Index), new { categoryId = categoryId });

            TempData["CategoryId"] = categoryId;
            TempData["SkillId"] = skillId;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid categoryId, Guid skillId, ResumeSkill model)
        {
            categoryId = (Guid)TempData["CategoryId"]!;
            skillId = (Guid)TempData["SkillId"]!;
            model.Id = skillId;
            model.CategoryId = categoryId;

            if (!ModelState.IsValid)
            {
                TempData["CategoryId"] = categoryId;
                TempData["SkillId"] = skillId;
                return View(model);
            }

            _context.ResumeSkills.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { categoryId = categoryId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ResumeSkills.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            var items = await _context.ResumeSkills
                .Where(x => x.CategoryId == model.CategoryId && x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            _context.ResumeSkills.UpdateRange(items);
            _context.ResumeSkills.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.ResumeSkills.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var previous = await _context.ResumeSkills
                .Where(x => x.CategoryId == model.CategoryId && x.Order < model.Order)
                .OrderByDescending(x => x.Order)
                .ThenBy(x => x.Id)
                .FirstOrDefaultAsync();

            if (previous is null)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var currentOrder = model.Order;
            model.Order = previous.Order;
            previous.Order = currentOrder;
            _context.ResumeSkills.Update(model);
            _context.ResumeSkills.Update(previous);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.ResumeSkills.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var next = await _context.ResumeSkills
                .Where(x => x.CategoryId == model.CategoryId && x.Order > model.Order)
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Id)
                .FirstOrDefaultAsync();

            if (next is null)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var currentOrder = model.Order;
            model.Order = next.Order;
            next.Order = currentOrder;
            _context.ResumeSkills.Update(next);
            _context.ResumeSkills.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
