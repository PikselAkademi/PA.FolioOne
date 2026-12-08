using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Areas.ManagementPanel.Models.ViewModels;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioItemsController : Controller
    {
        private readonly FolioOneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PortfolioItemsController(
            FolioOneDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.PortfolioItems
                .AsNoTracking()
                .Include(x => x.Category)
                .Select(x => new PortfolioItemVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    CategoryName =
                        x.Category != null ? x.Category.Title : string.Empty,
                })
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context.PortfolioItems
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.Category)
                .Include(x => x.Detail)
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var categories = await _context.PortfolioCategories
                .AsNoTracking()
                .ToListAsync();

            ViewData["Categories"] =
                new SelectList(categories, "Id", "Title");

            Guid id = Guid.NewGuid();
            var model = new PortfolioItem
            {
                Id = id,
                Detail = new PortfolioItemDetail
                {
                    Id = id,
                }
            };
            return View(model);
        }
    }
}
