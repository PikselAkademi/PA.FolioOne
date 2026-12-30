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

        if (model.ShowSkillCards)
            model.SkillCards = await _context.SkillCards
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .ToListAsync() ?? new List<SkillCard>();

        if (model.ShowTimeLine)
            model.TimeLines = await _context.TimeLines
                .AsNoTracking()
                .OrderBy(x => x.Date)
                .ToListAsync() ?? new List<TimeLine>();

        if (model.ShowBadges)
            model.AboutBadges = await _context.AboutBadges
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .ToListAsync() ?? new List<AboutBadge>();

        if (model.ShowSkills)
            model.Skills = await _context.Skills
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .ToListAsync() ?? new List<Skill>();

        if (model.ShowTestimonials)
            model.Testimonials = await _context.Testimonials
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .ToListAsync() ?? new List<Testimonial>();


        return View(model);
    }

    public async Task<IActionResult> Contact()
    {
        var model = await _context.ContactPages
            .AsNoTracking()
            .FirstOrDefaultAsync() ?? new ContactPage();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(
        string name,
        string email,
        string subject,
        string message)
    {
        string errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(subject) ||
            string.IsNullOrWhiteSpace(message))
        {
            errorMessage = true switch
            {
                _ when string.IsNullOrWhiteSpace(name) => "Ad soyad giriniz!",
                _ when string.IsNullOrWhiteSpace(email) => "Email adresi giriniz!",
                _ when string.IsNullOrWhiteSpace(subject) => "Konu giriniz!",
                _ when string.IsNullOrWhiteSpace(message) => "Mesaj giriniz!",
                _ => "Lütfen tüm alanları doldurunuz!"
            };

            return Json(new { Success = false, Message = errorMessage });
        }


    }

    public IActionResult Portfolio()
    {
        return View();
    }

    public IActionResult PortfolioDetail()
    {
        return View();
    }

    public async Task<IActionResult> Resume()
    {
        var model = new ResumeVM();

        model.Page = await _context.ResumePages
            .AsNoTracking()
            .FirstOrDefaultAsync() ?? new ResumePage();

        model.Categories = await _context.ResumeCategories
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .Include(x => x.Items.OrderBy(z => z.StartDate))
            .Include(x => x.Skills.OrderBy(z => z.Order))
            .AsSplitQuery()
            .ToListAsync() ?? new List<ResumeCategory>();

        //foreach (var category in model.Categories)
        //{
        //    await _context.Entry(category)
        //        .Collection(x => x.Items)
        //        .Query()
        //        .OrderBy(x => x.StartDate)
        //        .LoadAsync();

        //    await _context.Entry(category)
        //        .Collection(x => x.Skills)
        //        .Query()
        //        .OrderBy(x => x.Order)
        //        .LoadAsync();
        //}

        return View(model);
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
