namespace FitCheck.Web.Models.Domain
{
    public class OutfitAnalysis
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string CloudinaryPublicId { get; set; } = string.Empty;

        public string Occasion { get; set; } = string.Empty;

        public string Feedback { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; }

        public User User { get; set; } = null!;
    }
}