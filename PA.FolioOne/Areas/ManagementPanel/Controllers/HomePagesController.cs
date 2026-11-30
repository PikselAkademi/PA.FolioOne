using KB.ABZ.WebUi.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class HomePagesController : Controller
    {
        private readonly FolioOneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public HomePagesController(FolioOneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.HomePages.FirstOrDefaultAsync();

            if (model is null)
            {
                model = new HomePage
                {
                    Id = Guid.NewGuid(),
                    Title = string.Empty,
                    Keywords = string.Empty,
                    Description = string.Empty
                };
                await _context.HomePages.AddAsync(model);
                await _context.SaveChangesAsync();
            }

            return View(model);
        }

        public async Task<IActionResult> Update()
        {
            var model = await _context.HomePages.FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(HomePage model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.ImageFile is not null)
            {
                if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                    await FileUploader.DeleteAsync(_env, model.ImageUrl);

                model.ImageUrl = await FileUploader.UploadAsync(_env, model.ImageFile);
            }

            _context.HomePages.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
