using FitCheck.Web.Models.ViewModels;

namespace FitCheck.Web.Validation
{
    public class AnalyseRequestValidator
    {
        private const long MaximumFileSize =
            5 * 1024 * 1024;

        public static string? Validate(
            AnalyseRequest analyseRequest)
        {
            if (analyseRequest.Image == null ||
                analyseRequest.Image.Length == 0)
            {
                return "Please select an outfit photograph.";
            }

            var image = analyseRequest.Image;

            if (image.Length > MaximumFileSize)
            {
                return "The image must not exceed 5 MB.";
            }

            var extension = Path.GetExtension(
                image.FileName).ToLowerInvariant();

            var allowedExtensions = new[]
            {
                ".jpg",
                ".jpeg",
                ".png"
            };

            if (!allowedExtensions.Contains(extension))
            {
                return "Only JPG, JPEG and PNG images are supported.";
            }

            var contentType = image.ContentType.ToLowerInvariant();

            if ((extension == ".jpg" || extension == ".jpeg") &&
                contentType != "image/jpeg")
            {
                return "Invalid JPEG content type.";
            }

            if (extension == ".png" &&
                contentType != "image/png")
            {
                return "Invalid PNG content type.";
            }

            if (!HasValidFileSignature(image, extension))
            {
                return "The uploaded file is not a valid supported image.";
            }

            var allowedOccasions = new[]
            {
                "Casual",
                "Formal",
                "Office",
                "Date Night",
                "Party",
                "Wedding",
                "Smart Casual"
            };

            if (!allowedOccasions.Contains(
                analyseRequest.Occasion))
            {
                return "Please select a valid occasion.";
            }

            return null;
        }

        private static bool HasValidFileSignature(
            IFormFile image, string extension)
        {
            using (var stream = image.OpenReadStream())
            {
                using (var reader = new BinaryReader(stream))
                {
                    if (extension == ".jpg" ||
                        extension == ".jpeg")
                    {
                        var signature = new byte[]
                        {
                            0xFF, 0xD8, 0xFF
                        };

                        var header = reader.ReadBytes(
                            signature.Length);

                        return header.SequenceEqual(signature);
                    }

                    if (extension == ".png")
                    {
                        var signature = new byte[]
                        {
                            0x89, 0x50, 0x4E, 0x47,
                            0x0D, 0x0A, 0x1A, 0x0A
                        };

                        var header = reader.ReadBytes(
                            signature.Length);

                        return header.SequenceEqual(signature);
                    }

                    return false;
                }
            }
        }
    }
}