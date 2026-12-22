using System.Text.Json;

namespace FitCheck.Web.Models.ViewModels
{
    public class AnalyseResponse
    {
        public Guid Id { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string TransformedImageUrl { get; set; } = string.Empty;

        public string Occasion { get; set; } = string.Empty;

        public JsonElement Feedback { get; set; }

        public DateTime DateCreated { get; set; }
    }
}