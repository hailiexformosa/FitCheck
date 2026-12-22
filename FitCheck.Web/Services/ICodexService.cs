namespace FitCheck.Web.Services
{
    public interface ICodexService
    {
        Task<string> AnalyseOutfitAsync(
            IFormFile image, string occasion);
    }
}