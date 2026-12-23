namespace FitCheck.Web.Models.ViewModels
{
    public class FashionFeedbackViewModel
    {
        public int OverallRating { get; set; }

        public string Summary { get; set; } = string.Empty;

        public string OutfitStyle { get; set; } = string.Empty;

        public string ColourCoordination { get; set; } = string.Empty;

        public string OccasionSuitability { get; set; } = string.Empty;

        public List<string> RecommendedAccessories { get; set; }
            = new List<string>();

        public List<string> PossibleImprovements { get; set; }
            = new List<string>();

        public List<string> AlternativeStylingIdeas { get; set; }
            = new List<string>();

        public string FinalVerdict { get; set; } = string.Empty;
    }
}