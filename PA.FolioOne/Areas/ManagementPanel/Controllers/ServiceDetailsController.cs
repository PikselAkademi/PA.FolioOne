using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ServiceDetailsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ServiceDetailsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(Guid serviceId)
        {
            var service = await _context.Services
                .Include(x => x.Detail)
                .FirstOrDefaultAsync(x => x.Id == serviceId);

            if (service is null)
                return RedirectToAction(nameof(ServicesController.Index), "Services");

            var model = service.Detail;
            if (model is null)
            {
                model = new ServiceDetail
                {
                    Id = serviceId
                };

                await _context.ServiceDetails.AddAsync(model);
                await _context.SaveChangesAsync();
            }

            ViewData["ServiceId"] = serviceId;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid serviceId, ServiceDetail model)
        {
            model.Id = serviceId;
            if (!ModelState.IsValid)
            {
                ViewData["ServiceId"] = serviceId;
                return View("Index", model);
            }

            model.Service = null;
            _context.ServiceDetails.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { serviceId = serviceId });
        }
    }
}
