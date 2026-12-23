namespace FitCheck.Web.Models.ViewModels
{
    public class OutfitHistoryViewModel
    {
        public Guid Id { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string Occasion { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; }

        public int OverallRating { get; set; }

        public string Summary { get; set; } = string.Empty;

        public string OutfitStyle { get; set; } = string.Empty;
    }
}