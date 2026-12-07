using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;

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
    }
}
