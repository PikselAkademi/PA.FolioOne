using PA.FolioOne.Models.Entities;

namespace PA.FolioOne.Models.ViewModels
{
    public class ResumeVM
    {
        public ResumePage Page { get; set; } = new ResumePage();
        public List<ResumeCategory> Categories { get; set; } = new List<ResumeCategory>();
    }
}
