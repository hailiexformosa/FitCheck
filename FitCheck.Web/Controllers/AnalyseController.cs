using FitCheck.Web.Models.Domain;
using FitCheck.Web.Models.ViewModels;
using FitCheck.Web.Repositories;
using FitCheck.Web.Services;
using FitCheck.Web.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace FitCheck.Web.Controllers
{
    [Authorize]
    [Route("api/analyse")]
    public class AnalyseController : Controller
    {
        private readonly ICloudinaryService cloudinaryService;
        private readonly ICodexService codexService;
        private readonly IOutfitAnalysisRepository outfitAnalysisRepository;
        private readonly IUserRepository userRepository;
        private readonly ILogger<AnalyseController> logger;

        public AnalyseController(
            ICloudinaryService cloudinaryService,
            ICodexService codexService,
            IOutfitAnalysisRepository outfitAnalysisRepository,
            IUserRepository userRepository,
            ILogger<AnalyseController> logger)
        {
            this.cloudinaryService = cloudinaryService;
            this.codexService = codexService;
            this.outfitAnalysisRepository = outfitAnalysisRepository;
            this.userRepository = userRepository;
            this.logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Analyse(
            [FromForm] AnalyseRequest analyseRequest)
        {
            var userIdClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            try
            {
                var user = userRepository.Get(userId);

                if (user == null)
                {
                    return Unauthorized();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Database user verification failed.");

                return StatusCode(500, new
                {
                    message = "The database is currently unavailable."
                });
            }

            var validationError =
                AnalyseRequestValidator.Validate(analyseRequest);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var image = analyseRequest.Image!;

            string feedback;

            try
            {
                feedback =
                    await codexService.AnalyseOutfitAsync(
                        image, analyseRequest.Occasion);
            }
            catch (TimeoutException ex)
            {
                logger.LogError(ex,
                    "Codex analysis timed out.");

                return StatusCode(504, new
                {
                    message = "Codex analysis timed out. Please try again."
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Codex analysis failed.");

                return StatusCode(503, new
                {
                    message = "The Codex AI service is currently unavailable."
                });
            }

            string publicId = string.Empty;
            string imageUrl;
            string transformedImageUrl;

            try
            {
                var uploadResult =
                    await cloudinaryService.UploadImageAsync(image);

                publicId = uploadResult.PublicId;

                imageUrl = uploadResult.SecureUrl.ToString();

                transformedImageUrl =
                    cloudinaryService.GetTransformedImageUrl(
                        publicId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Cloudinary image processing failed.");

                await CleanupImageAsync(publicId);

                return StatusCode(503, new
                {
                    message = "The Cloudinary image service is currently unavailable."
                });
            }

            var analysisSaved = false;

            try
            {
                using (var document = JsonDocument.Parse(feedback))
                {
                    var outfitAnalysis = new OutfitAnalysis
                    {
                        Id = Guid.NewGuid(),

                        UserId = userId,

                        ImageUrl = imageUrl,

                        CloudinaryPublicId = publicId,

                        Occasion = analyseRequest.Occasion,

                        Feedback = feedback,

                        DateCreated = DateTime.UtcNow
                    };

                    var savedAnalysis =
                        outfitAnalysisRepository.Add(outfitAnalysis);

                    analysisSaved = true;

                    var analyseResponse = new AnalyseResponse
                    {
                        Id = savedAnalysis.Id,

                        ImageUrl = savedAnalysis.ImageUrl,

                        TransformedImageUrl = transformedImageUrl,

                        Occasion = savedAnalysis.Occasion,

                        Feedback = document.RootElement.Clone(),

                        DateCreated = savedAnalysis.DateCreated
                    };

                    return Ok(analyseResponse);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Saving outfit analysis failed.");

                return StatusCode(500, new
                {
                    message = "The outfit analysis could not be saved."
                });
            }
            finally
            {
                if (!analysisSaved)
                {
                    await CleanupImageAsync(publicId);
                }
            }
        }

        private async Task CleanupImageAsync(string publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId))
            {
                return;
            }

            try
            {
                await cloudinaryService.DeleteImageAsync(publicId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Cloudinary image cleanup failed.");
            }
        }
    }
}