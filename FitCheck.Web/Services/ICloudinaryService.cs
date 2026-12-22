using CloudinaryDotNet.Actions;

namespace FitCheck.Web.Services
{
    public interface ICloudinaryService
    {
        Task<ImageUploadResult> UploadImageAsync(IFormFile image);

        string GetTransformedImageUrl(string publicId);

        Task DeleteImageAsync(string publicId);
    }
}