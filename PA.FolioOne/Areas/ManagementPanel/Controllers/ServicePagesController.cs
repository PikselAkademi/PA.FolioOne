using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ServicePagesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ServicePagesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.ServicePages.FirstOrDefaultAsync();
            if (model is null)
            {
                model = new ServicePage
                {
                    Id = Guid.NewGuid()
                };

                await _context.ServicePages.AddAsync(model);
                await _context.SaveChangesAsync();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ServicePage model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            _context.ServicePages.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
