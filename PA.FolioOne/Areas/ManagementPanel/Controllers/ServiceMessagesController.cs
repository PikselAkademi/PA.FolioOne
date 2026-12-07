using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ServiceMessagesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ServiceMessagesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(Guid? serviceId)
        {
            if (serviceId is null)
            {
                var messages = await _context.ServiceMessages
                    .AsNoTracking()
                    .Include(x => x.Service)
                    .OrderByDescending(x => x.SendedAt)
                    .ToListAsync();

                return View(messages);
            }

            var model = await _context.ServiceMessages
                .AsNoTracking()
                .Include(x => x.Service)
                .Where(x => x.ServiceId == serviceId)
                .OrderByDescending(x => x.SendedAt)
                .ToListAsync();

            ViewData["ServiceId"] = serviceId;

            return View(model);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var model = await _context.ServiceMessages
                .AsNoTracking()
                .Include(x => x.Service)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var model = await _context.ServiceMessages.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            model.IsRead = true;
            _context.ServiceMessages.Update(model);
            await _context.SaveChangesAsync();

            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ServiceMessages.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            _context.ServiceMessages.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { Success = true });
        }
    }
}
