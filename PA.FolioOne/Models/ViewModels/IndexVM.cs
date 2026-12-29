using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Models.ViewModels
{
    public class IndexVM
    {
        public HomePage Page { get; set; } = new HomePage();
        public List<SocialLink> Links { get; set; } = new List<SocialLink>();
    }
}
