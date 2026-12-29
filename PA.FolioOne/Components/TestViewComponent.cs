using Microsoft.AspNetCore.Mvc;

namespace PA.FolioOne.Components
{
    public class TestViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(new ComponentTest());
        }
    }

    public class ComponentTest
    {
        public string Title { get; set; } = "Piksel";
        public string Description { get; set; } = "Hello World!";
    }
}
