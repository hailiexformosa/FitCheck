namespace FitCheck.Web.Models.ViewModels
{
    public class OutfitDetailsViewModel
    {
        public Guid Id { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string TransformedImageUrl { get; set; } = string.Empty;

        public string Occasion { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; }

        public FashionFeedbackViewModel Feedback { get; set; }
            = new FashionFeedbackViewModel();
    }
}