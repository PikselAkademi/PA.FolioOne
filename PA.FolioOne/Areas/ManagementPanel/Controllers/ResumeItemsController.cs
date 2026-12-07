using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ResumeItemsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ResumeItemsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.ResumeItems
                .AsNoTracking()
                .Include(x => x.Category)
                .OrderBy(x => x.Category!.Order)
                .ThenBy(x => x.StartDate)
                .ToListAsync();

            return View(model);
        }

        //TODO: Çoklu kategori listesi ile create işlemi eklenecek!

        public async Task<IActionResult> Index(Guid categoryId)
        {
            var model = await _context.ResumeItems
                .AsNoTracking()
                .Where(x => x.CategoryId == categoryId)
                .OrderBy(x => x.StartDate)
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
        public async Task<IActionResult> Create(Guid categoryId, ResumeItem model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = categoryId;
                return View();
            }

            model.Id = Guid.NewGuid();
            model.CategoryId = categoryId;
            await _context.ResumeItems.AddAsync(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { categoryId = categoryId });
        }

        public async Task<IActionResult> Update(Guid categoryId, Guid itemId)
        {
            var model = await _context.ResumeItems.FindAsync(itemId);
            if (model is null)
                return RedirectToAction(nameof(Index), new { categoryId = categoryId });

            TempData["CategoryId"] = categoryId;
            TempData["ItemId"] = itemId;
            return View(model);
        }

        //[Route("ManagementPanel/ResumeItems/Update/{categoryId:guid}/{itemId:guid}")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid categoryId, Guid itemId, ResumeItem model)
        {
            categoryId = (Guid)TempData["CategoryId"]!;
            itemId = (Guid)TempData["ItemId"]!;
            model.Id = itemId;
            model.CategoryId = categoryId;

            if (!ModelState.IsValid)
            {
                TempData["CategoryId"] = categoryId;
                TempData["ItemId"] = itemId;
                return View(model);
            }

            _context.ResumeItems.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { categoryId = categoryId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ResumeItems.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            _context.ResumeItems.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { Success = true });
        }
    }
}
