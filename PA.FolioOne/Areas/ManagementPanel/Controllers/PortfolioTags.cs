using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioTags : Controller
    {
        private readonly FolioOneDbContext _context;

        public PortfolioTags(FolioOneDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {
            var model = await _context.PortfolioTags
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return PartialView("_TagList", model);
        }
    }
}
