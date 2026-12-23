using KB.ABZ.WebUi.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Areas.ManagementPanel.Models.ViewModels;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioItemsController : Controller
    {
        private readonly FolioOneDbContext _context;
        private readonly IWebHostEnvironment _env;

        private bool _errorOccured;
        private bool ErrorOccured
        {
            get => _errorOccured;
            set
            {
                _errorOccured = value;
            }
        }

        public PortfolioItemsController(
            FolioOneDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.PortfolioItems
                .AsNoTracking()
                .Include(x => x.Category)
                .Select(x => new PortfolioItemVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    CategoryName =
                        x.Category != null ? x.Category.Title : string.Empty,
                })
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context.PortfolioItems
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.Category)
                .Include(x => x.Detail)
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["Categories"] = await GetCategoriesAsSelectList();

            Guid id = Guid.NewGuid();
            var model = new PortfolioItem
            {
                Id = id,
                Detail = new PortfolioItemDetail
                {
                    Id = id,
                }
            };
            return View(model);
        }

        private async Task<SelectList> GetCategoriesAsSelectList(Guid? selectedId = null)
        {
            var categories = await _context.PortfolioCategories
                .AsNoTracking()
                .ToListAsync();

            if (selectedId != null && selectedId != Guid.Empty)
                return new SelectList(categories, "Id", "Title", selectedId);
            else
                return new SelectList(categories, "Id", "Title");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PortfolioItem model, IFormFile image)
        {
            if (!ModelState.IsValid)
                ErrorOccured = true;

            if (model.Detail is null)
            {
                ModelState.AddModelError("Detail", "Model detayı zorunludur!");
                ErrorOccured = true;
            }

            if (model.Id != model.Detail?.Id)
            {

                ModelState.AddModelError("Id", "Model ID'si ile detay ID'si uyuşmuyor!");
                //ModelState.AddModelError("Detail.Id", "Model ID'si ile detay ID'si uyuşmuyor!");
                ErrorOccured = true;
            }

            if (ErrorOccured)
            {
                ViewData["Categories"] = await GetCategoriesAsSelectList();
                ErrorOccured = false;
                return View(model);
            }

            if (image is not null)
                model.ImageUrl = await FileUploader.UploadAsync(_env, image);

            await _context.PortfolioItems.AddAsync(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Detail), new { id = model.Id });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.PortfolioItems
                .Where(x => x.Id == id)
                .Include(x => x.Detail)
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Index));

            ViewData["Categories"] = await GetCategoriesAsSelectList(model.CategoryId);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PortfolioItem model, IFormFile? image)
        {
            if (!ModelState.IsValid)
                ErrorOccured = true;

            if (model.Detail is null)
            {
                ModelState.AddModelError("Detail", "Model detayı zorunludur!");
                ErrorOccured = true;
            }

            if (model.Id != model.Detail?.Id)
            {

                ModelState.AddModelError("Id", "Model ID'si ile detay ID'si uyuşmuyor!");
                //ModelState.AddModelError("Detail.Id", "Model ID'si ile detay ID'si uyuşmuyor!");
                ErrorOccured = true;
            }

            if (ErrorOccured)
            {
                ViewData["Categories"] = await GetCategoriesAsSelectList(model.CategoryId);
                ErrorOccured = false;
                return View(model);
            }

            if (image is not null)
            {
                if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                    await FileUploader.DeleteAsync(_env, model.ImageUrl);

                model.ImageUrl = await FileUploader.UploadAsync(_env, image);
            }

            _context.PortfolioItems.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Detail), new { id = model.Id });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.PortfolioItems
                .Where(x => x.Id == id)
                .Include(x => x.Detail)
                .Include(x => x.Images)
                .Include(x => x.Cards)
                .Include(x => x.Tags)
                .FirstOrDefaultAsync();

            if (model is null)
                return Json(new { Success = false, Message = "Model bulunamadı!" });

            if (model.Images is not null && model.Images.Any())
                return Json(new { Success = false, Message = "Önce resimleri silmelisiniz!" });

            if (model.Cards is not null && model.Cards.Any())
                return Json(new { Success = false, Message = "Önce kartları silmelisiniz!" });

            if (model.Tags is not null && model.Tags.Any())
                return Json(new { Success = false, Message = "Önce etiketleri silmelisiniz!" });

            _context.PortfolioItems.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { Success = true });
        }
    }
}
