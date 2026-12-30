using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PA.FolioOne.Models;
using PA.FolioOne.Models.Entities;
using PA.FolioOne.Models.ViewModels;
using System.Diagnostics;

namespace PA.FolioOne.Controllers;

public class HomeController : Controller
{
    private readonly FolioOneDbContext _context;

    public HomeController(FolioOneDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        IndexVM model = new IndexVM();
        model.Page = await _context.HomePages
            .AsNoTracking()
            .FirstOrDefaultAsync() ?? new HomePage();

        model.Links = await _context.SocialLinks
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> About()
    {
        var model = await _context.AboutPages
            .AsNoTracking()
            .FirstOrDefaultAsync() ?? new AboutPage();

        model.SkillCards = await _context.SkillCards
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .ToListAsync() ?? new List<SkillCard>();

        model.TimeLines = await _context.TimeLines
            .AsNoTracking()
            .OrderBy(x => x.Date)
            .ToListAsync() ?? new List<TimeLine>();

        model.AboutBadges = await _context.AboutBadges
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .ToListAsync() ?? new List<AboutBadge>();

        model.Skills = await _context.Skills
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .ToListAsync() ?? new List<Skill>();

        model.Testimonials = await _context.Testimonials
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .ToListAsync() ?? new List<Testimonial>();


        return View(model);
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Portfolio()
    {
        return View();
    }

    public IActionResult PortfolioDetail()
    {
        return View();
    }

    public IActionResult Resume()
    {
        return View();
    }

    public IActionResult Services()
    {
        return View();
    }

    public IActionResult ServiceDetail()
    {
        return View();
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }


    public IActionResult Test()
    {
        return View(new PageTest());
    }
}

public class PageTest
{
    public string Title { get; set; } = "Hello World";
}
