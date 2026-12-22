using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FitCheck.Web.Models.Configuration;
using Microsoft.Extensions.Options;

namespace FitCheck.Web.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary cloudinary;

        public CloudinaryService(
            IOptions<CloudinarySettings> cloudinarySettings)
        {
            var settings = cloudinarySettings.Value;

            var account = new Account(
                settings.CloudName,
                settings.ApiKey,
                settings.ApiSecret);

            cloudinary = new Cloudinary(account);

            cloudinary.Api.Secure = true;
        }

        public async Task<ImageUploadResult> UploadImageAsync(
            IFormFile image)
        {
            using (var stream = image.OpenReadStream())
            {
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(
                        image.FileName, stream),

                    PublicId = Guid.NewGuid().ToString(),

                    Folder = "fitcheck/outfits",

                    Type = "authenticated",

                    Overwrite = false
                };

                var uploadResult =
                    await cloudinary.UploadAsync(uploadParams);

                if (uploadResult.Error != null)
                {
                    throw new InvalidOperationException(
                        "Cloudinary image upload failed.");
                }

                return uploadResult;
            }
        }

        public string GetTransformedImageUrl(string publicId)
        {
            var transformation = new Transformation()
                .Width(400)
                .Height(500)
                .Crop("fill")
                .Gravity("auto")
                .Quality("auto")
                .FetchFormat("auto");

            var imageUrl = cloudinary.Api.UrlImgUp
                .Type("authenticated")
                .Transform(transformation)
                .Signed(true)
                .BuildUrl(publicId);

            return imageUrl;
        }

        public async Task DeleteImageAsync(string publicId)
        {
            var deletionParams = new DeletionParams(publicId)
            {
                ResourceType = ResourceType.Image,
                Type = "authenticated"
            };

            var result =
                await cloudinary.DestroyAsync(deletionParams);

            if (result.Result != "ok" &&
                result.Result != "not found")
            {
                throw new InvalidOperationException(
                    "Cloudinary image deletion failed.");
            }
        }
    }
}