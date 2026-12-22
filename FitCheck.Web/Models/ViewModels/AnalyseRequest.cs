namespace FitCheck.Web.Models.ViewModels
{
    public class AnalyseRequest
    {
        public IFormFile? Image { get; set; }

        public string Occasion { get; set; } = string.Empty;
    }
}