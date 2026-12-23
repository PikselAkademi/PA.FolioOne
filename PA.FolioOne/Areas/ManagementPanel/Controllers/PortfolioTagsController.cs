using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioTagsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public PortfolioTagsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {
            var model = await _context.PortfolioTags
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return PartialView("_TagList", model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string tagName)
        {
            if (string.IsNullOrWhiteSpace(tagName))
                return Json(new { Success = false, Message = "Etiket adı boş olamaz!" });

            await _context.PortfolioTags.AddAsync(new PortfolioTag
            {
                Id = Guid.NewGuid(),
                Name = tagName
            });
            await _context.SaveChangesAsync();

            return Json(new { Success = true, Message = "Etiket eklendi." });
        }

        [HttpGet]
        public async Task<IActionResult> GetTag(Guid id)
        {
            var model = await _context.PortfolioTags
                .AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (model is null)
                return Json(new { Success = false, Message = "Etiket bulunamadı!" });

            //TODO: Model serilizasyonu
            return Json(new { Success = true, Data = model });
        }

        [HttpPost]
        public async Task<IActionResult> Update(Guid id, string tagName)
        {
            if (string.IsNullOrWhiteSpace(tagName))
                return Json(new { Success = false, Message = "Etiket adı boş olamaz!" });

            var model = await _context.PortfolioTags.FindAsync(id);
            if (model is null)
                return Json(new { Success = false, Message = "Etiket bulunamadı!" });

            model.Name = tagName;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Json(new { Success = true, Message = "Güncellendi." });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.PortfolioTags
                .Where(x => x.Id == id)
                .Include(x => x.Items)
                .FirstOrDefaultAsync();

            if (model is null)
                return Json(new { Success = false, Message = "Etiket bulunamadı!" });

            if (model.Items?.Any() ?? false)
                return Json(new { Success = false, Message = "Etiketi silmeden önce ilişkilerini silmelisiniz!" });

            _context.PortfolioTags.Remove(model);
            //_context.Entry(model).State = EntityState.Deleted;
            await _context.SaveChangesAsync();

            return Json(new { Success = true, Message = "Etiket silindi." });
        }
    }
}
