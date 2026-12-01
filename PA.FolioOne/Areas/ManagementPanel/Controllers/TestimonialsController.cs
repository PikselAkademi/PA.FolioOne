using KB.ABZ.WebUi.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPaanel")]
    public class TestimonialsController : Controller
    {
        private readonly FolioOneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TestimonialsController(
            FolioOneDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.Testimonials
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
        public async Task<IActionResult> Create(Testimonial model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();

            if (model.ImageFile is not null)
                model.ImageUrl = await FileUploader.UploadAsync(_env, model.ImageFile);

            var maxOrder = await _context.Testimonials.MaxAsync(x => x.Order);

            model.Order = (byte)(maxOrder + 1);

            await _context.Testimonials.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var model = await _context.Testimonials.FindAsync(id);

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, Testimonial model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.ImageFile is not null)
            {
                if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                    await FileUploader.DeleteAsync(_env, model.ImageUrl);

                model.ImageUrl = await FileUploader.UploadAsync(_env, model.ImageFile);
            }

            _context.Testimonials.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.Testimonials.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            var items = await _context.Testimonials
                .Where(x => x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                await FileUploader.DeleteAsync(_env, model.ImageUrl);

            _context.Testimonials.UpdateRange(items);
            _context.Testimonials.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.Testimonials.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            if (model.Order == 1)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var pre = await _context.Testimonials
                .Where(x => x.Order == model.Order - 1)
                .FirstOrDefaultAsync();

            model.Order--;
            pre!.Order++;
            _context.Testimonials.Update(model);
            _context.Testimonials.Update(pre);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.Testimonials.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var max = await _context.Testimonials.MaxAsync(x => x.Order);
            if (model.Order == max)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var next = await _context.Testimonials
                .Where(x => x.Order == model.Order + 1)
                .FirstOrDefaultAsync();

            next!.Order--;
            model.Order++;
            _context.Testimonials.Update(next);
            _context.Testimonials.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
