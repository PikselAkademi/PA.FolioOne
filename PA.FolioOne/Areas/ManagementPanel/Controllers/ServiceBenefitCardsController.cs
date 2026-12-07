using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ServiceBenefitCardsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ServiceBenefitCardsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(Guid serviceId)
        {
            var model = await _context.ServiceBenefitCards
                .AsNoTracking()
                .Where(x => x.ServiceId == serviceId)
                .OrderBy(x => x.Order)
                .ToListAsync();

            ViewData["ServiceId"] = serviceId;

            return View(model);
        }

        public IActionResult Create(Guid serviceId)
        {
            ViewData["ServiceId"] = serviceId;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid serviceId, ServiceBenefitCard model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ServiceId"] = serviceId;
                return View(model);
            }

            model.Id = Guid.NewGuid();
            model.ServiceId = serviceId;

            var maxOrder = await _context.ServiceBenefitCards
                .Where(x => x.ServiceId == serviceId)
                .MaxAsync(x => (byte?)x.Order) ?? 0;

            model.Order = (byte)(maxOrder + 1);
            model.Service = null;
            await _context.ServiceBenefitCards.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { serviceId = serviceId });
        }

        public async Task<IActionResult> Update(Guid serviceId, Guid id)
        {
            var model = await _context.ServiceBenefitCards.FindAsync(id);
            if (model is null)
                return RedirectToAction(nameof(Index), new { serviceId = serviceId });

            ViewData["ServiceId"] = model.ServiceId;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid serviceId, Guid id, ServiceBenefitCard model)
        {
            model.Id = id;
            model.ServiceId = serviceId;

            if (!ModelState.IsValid)
            {
                ViewData["ServiceId"] = serviceId;
                return View(model);
            }

            model.Service = null;
            _context.ServiceBenefitCards.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { serviceId = serviceId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ServiceBenefitCards.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            var items = await _context.ServiceBenefitCards
                .Where(x => x.ServiceId == model.ServiceId && x.Order > model.Order)
                .ToListAsync();

            foreach (var item in items)
                item.Order--;

            _context.ServiceBenefitCards.UpdateRange(items);
            _context.ServiceBenefitCards.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveUp(Guid id)
        {
            var model = await _context.ServiceBenefitCards.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var previous = await _context.ServiceBenefitCards
                .Where(x => x.ServiceId == model.ServiceId && x.Order < model.Order)
                .OrderByDescending(x => x.Order)
                .FirstOrDefaultAsync();

            if (previous is null)
                return Json(new { Success = true, Message = "Zaten en üstte!" });

            var currentOrder = model.Order;
            model.Order = previous.Order;
            previous.Order = currentOrder;
            _context.ServiceBenefitCards.Update(model);
            _context.ServiceBenefitCards.Update(previous);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MoveDown(Guid id)
        {
            var model = await _context.ServiceBenefitCards.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Bulunamadı!" });

            var next = await _context.ServiceBenefitCards
                .Where(x => x.ServiceId == model.ServiceId && x.Order > model.Order)
                .OrderBy(x => x.Order)
                .FirstOrDefaultAsync();

            if (next is null)
                return Json(new { Success = false, Message = "Zaten en altta!" });

            var currentOrder = model.Order;
            model.Order = next.Order;
            next.Order = currentOrder;
            _context.ServiceBenefitCards.Update(next);
            _context.ServiceBenefitCards.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
