using Microsoft.AspNetCore.Mvc;

namespace PA.FolioOne.Components
{
    public class TestViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
