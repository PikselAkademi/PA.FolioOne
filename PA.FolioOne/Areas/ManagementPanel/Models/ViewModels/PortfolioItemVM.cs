namespace PA.FolioOne.Areas.ManagementPanel.Models.ViewModels
{
    public class PortfolioItemVM
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }
}
