using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;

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

        public async Task<IActionResult> Index(Guid id)
        {
            var model = await _context.ResumeItems
                .AsNoTracking()
                .Where(x => x.CategoryId == id)
                .OrderBy(x => x.StartDate)
                .ToListAsync();

            return View(model);
        }
    }
}
