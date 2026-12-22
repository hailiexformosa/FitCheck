using FitCheck.Web.Models.Domain;

namespace FitCheck.Web.Repositories
{
    public interface IOutfitAnalysisRepository
    {
        OutfitAnalysis Add(OutfitAnalysis outfitAnalysis);

        IEnumerable<OutfitAnalysis> GetAll(Guid userId);

        OutfitAnalysis? Get(Guid id, Guid userId);
    }
}