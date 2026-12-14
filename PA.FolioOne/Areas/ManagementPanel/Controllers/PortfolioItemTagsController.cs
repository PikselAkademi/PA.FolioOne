using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Areas.ManagementPanel.Controllers
{
    [Area("ManagementPanel")]
    public class PortfolioItemTagsController : Controller
    {
        private readonly FolioOneDbContext _context;

        public PortfolioItemTagsController(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(Guid id)
        {
            var model = await _context.PortfolioItems
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.Tags)
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction("Index", "PortfolioItems");

            var tags = await _context.PortfolioTags
                .AsNoTracking()
                .ToListAsync();

            ViewData["Tags"] = new SelectList(tags, "Id", "Name");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddTag(Guid itemId, Guid tagId)
        {
            var item = await _context.PortfolioItems
                .Where(x => x.Id == itemId)
                .Include(x => x.Tags)
                .FirstOrDefaultAsync();

            if (item is null)
                return Json(new { Success = false, Message = "Öğe bulunamadı!" });

            if (item.Tags is null)
                item.Tags = new List<PortfolioTag>();

            if (item.Tags.Any(x => x.Id == tagId))
                return Json(new { Success = false, Message = "Etiket zaten eklenmiş!" });

            var tag = await _context.PortfolioTags
                .FindAsync(tagId);

            if (tag is null)
                return Json(new { Success = false, Message = "Etiket bulunamadı!" });

            item.Tags.Add(tag);
            _context.PortfolioItems.Update(item);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveTag(Guid itemId, Guid tagId)
        {
            var item = await _context.PortfolioItems
                .Where(x => x.Id == itemId)
                .Include(x => x.Tags)
                .FirstOrDefaultAsync();

            if (item is null)
                return Json(new { Success = false, Message = "Öğe bulunamadı!" });

            if (item.Tags is null)
                return Json(new { Success = false, Message = "Öğenin etiketi yok!" });

            if (!item.Tags.Any(x => x.Id == tagId))
                return Json(new { Success = false, Message = "Etiket öğeye eklenmemiş!" });

            item.Tags.Remove(item.Tags.First(x => x.Id == tagId));
            _context.PortfolioItems.Update(item);
            await _context.SaveChangesAsync();
            return Json(new { Success = true });
        }
    }
}
