using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioCategoriesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public PortfolioCategoriesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.PortfolioCategories
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .ToListAsync();

            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PortfolioCategory model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();
            await _context.PortfolioCategories.AddAsync(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var model = await _context.PortfolioCategories.FindAsync(id);

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, PortfolioCategory model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.PortfolioCategories.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.PortfolioCategories.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Kategori bulunamadı!" });

            if (model.Items is null)
                model.Items = new List<PortfolioItem>();

            await _context.Entry(model)
                .Collection(x => x.Items)
                .LoadAsync();

            if (model.Items.Any())
                return Json(new { Success = false, Message = "Önce kateriyle ilişkili öğeleri silin veya kategorilerini değiştirin!" });

            _context.PortfolioCategories.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { Success = true, Message = "Silindi." });
        }
    }
}
