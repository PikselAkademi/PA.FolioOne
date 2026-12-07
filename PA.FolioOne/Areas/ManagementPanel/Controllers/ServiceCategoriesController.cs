using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class ServiceCategoriesController : Controller
    {
        private readonly FolioOneDbContext _context;

        public ServiceCategoriesController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.ServiceCategories
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceCategory model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();
            model.Services = null;
            await _context.ServiceCategories.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var model = await _context.ServiceCategories.FindAsync(id);
            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, ServiceCategory model)
        {
            model.Id = id;
            if (!ModelState.IsValid)
                return View(model);

            model.Services = null;
            _context.ServiceCategories.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ServiceCategories.FindAsync(id);
            if (model is null)
                return Json(new { Success = false });

            if (model.Services is null)
                model.Services = new List<Service>();

            await _context.Entry(model)
                .Collection(x => x.Services!)
                .LoadAsync();

            _context.Services.RemoveRange(model.Services);
            _context.ServiceCategories.Remove(model);

            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
