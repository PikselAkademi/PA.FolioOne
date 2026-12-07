using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ResumeCategoriesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ResumeCategoriesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.ResumeCategories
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
        public async Task<IActionResult> Create(ResumeCategory model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();

            var maxOrder = await _context.ResumeCategories.MaxAsync(x => x.Order);

            model.Order = (byte)(maxOrder + 1);

            await _context.ResumeCategories.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var model = await _context.ResumeCategories.FindAsync(id);

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, ResumeCategory model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.ResumeCategories.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ResumeCategories.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            if (model.Items is null)
                model.Items = new List<ResumeItem>();

            await _context.Entry(model)
                .Collection(x => x.Items!)
                .LoadAsync();

            _context.ResumeItems.RemoveRange(model.Items);

            if (model.Skills is null)
                model.Skills = new List<ResumeSkill>();

            await _context.Entry(model)
                .Collection(x => x.Skills!)
                .LoadAsync();

            _context.ResumeSkills.RemoveRange(model.Skills);


            var items = await _context.ResumeCategories
                .Where(x => x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            _context.ResumeCategories.UpdateRange(items);
            _context.ResumeCategories.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.ResumeCategories.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            if (model.Order == 1)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var pre = await _context.ResumeCategories
                .Where(x => x.Order == model.Order - 1)
                .FirstOrDefaultAsync();

            model.Order--;
            pre!.Order++;
            _context.ResumeCategories.Update(model);
            _context.ResumeCategories.Update(pre);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.ResumeCategories.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var max = await _context.ResumeCategories.MaxAsync(x => x.Order);
            if (model.Order == max)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var next = await _context.ResumeCategories
                .Where(x => x.Order == model.Order + 1)
                .FirstOrDefaultAsync();

            next!.Order--;
            model.Order++;
            _context.ResumeCategories.Update(next);
            _context.ResumeCategories.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
