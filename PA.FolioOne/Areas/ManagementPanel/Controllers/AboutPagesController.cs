using KB.ABZ.WebUi.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class AboutPagesController : Controller
    {
        private readonly FolioOneDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AboutPagesController(FolioOneDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.AboutPages.FirstOrDefaultAsync();

            if (model is null)
            {
                model = new AboutPage
                {
                    Id = Guid.NewGuid(),
                    PageTitle = string.Empty,
                    PageDescription = string.Empty,
                    UpperTitle = string.Empty,
                    Title = string.Empty,
                    Description = string.Empty
                };
                await _context.AboutPages.AddAsync(model);
                await _context.SaveChangesAsync();
            }

            return View(model);
        }

        public async Task<IActionResult> Update()
        {
            var model = await _context.AboutPages.FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(AboutPage model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.ImageFile is not null)
            {
                if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                    await FileUploader.DeleteAsync(_env, model.ImageUrl);

                model.ImageUrl = await FileUploader.UploadAsync(_env, model.ImageFile);
            }

            if (model.RightButtonFile is not null)
            {
                if (!string.IsNullOrWhiteSpace(model.RightButtonUrl))
                    await FileUploader.DeleteAsync(_env, model.RightButtonUrl);

                model.RightButtonUrl = await FileUploader.UploadAsync(_env, model.RightButtonFile);
            }

            _context.AboutPages.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
