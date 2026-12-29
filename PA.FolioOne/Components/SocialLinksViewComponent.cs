using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;

namespace PA.FolioOne.Components
{
    public class SocialLinksViewComponent : ViewComponent
    {
        private readonly FolioOneDbContext _context;

        public SocialLinksViewComponent(FolioOneDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _context.SocialLinks
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .ToListAsync();

            return View(model);
        }

    }
}
