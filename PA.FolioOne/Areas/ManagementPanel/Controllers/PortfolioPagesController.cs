using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioPagesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public PortfolioPagesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.PortfolioPages.FirstOrDefaultAsync();
            if (model is null)
            {
                model = new PortfolioPage
                {
                    Id = Guid.NewGuid()
                };

                await _context.PortfolioPages.AddAsync(model);
                await _context.SaveChangesAsync();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(PortfolioPage model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            _context.PortfolioPages.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
