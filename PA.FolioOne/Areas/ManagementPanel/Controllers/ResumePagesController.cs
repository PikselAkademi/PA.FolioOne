using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ResumePagesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ResumePagesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.ResumePages.FirstOrDefaultAsync();
            if (model is null)
            {
                model = new ResumePage
                {
                    Id = Guid.NewGuid()
                };

                await _context.ResumePages.AddAsync(model);
                await _context.SaveChangesAsync();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ResumePage model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            _context.ResumePages.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
