using FitCheck.Web.Data;
using FitCheck.Web.Models.Domain;

namespace FitCheck.Web.Repositories
{
    public class OutfitAnalysisRepository : IOutfitAnalysisRepository
    {
        private readonly FitCheckDbContext fitCheckDbContext;

        public OutfitAnalysisRepository(
            FitCheckDbContext fitCheckDbContext)
        {
            this.fitCheckDbContext = fitCheckDbContext;
        }

        public OutfitAnalysis Add(OutfitAnalysis outfitAnalysis)
        {
            fitCheckDbContext.OutfitAnalysis.Add(outfitAnalysis);
            fitCheckDbContext.SaveChanges();

            return outfitAnalysis;
        }

        public IEnumerable<OutfitAnalysis> GetAll(Guid userId)
        {
            return fitCheckDbContext.OutfitAnalysis
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.DateCreated)
                .ToList();
        }

        public OutfitAnalysis? Get(Guid id, Guid userId)
        {
            return fitCheckDbContext.OutfitAnalysis
                .FirstOrDefault(x => x.Id == id &&
                    x.UserId == userId);
        }
    }
}