using FitCheck.Web.Models.ViewModels;
using FitCheck.Web.Repositories;
using FitCheck.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace FitCheck.Web.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly IOutfitAnalysisRepository outfitAnalysisRepository;
        private readonly IUserRepository userRepository;
        private readonly ICloudinaryService cloudinaryService;
        private readonly ILogger<HistoryController> logger;

        public HistoryController(
            IOutfitAnalysisRepository outfitAnalysisRepository,
            IUserRepository userRepository,
            ICloudinaryService cloudinaryService,
            ILogger<HistoryController> logger)
        {
            this.outfitAnalysisRepository = outfitAnalysisRepository;
            this.userRepository = userRepository;
            this.cloudinaryService = cloudinaryService;
            this.logger = logger;
        }


        [HttpGet]
        public IActionResult Index()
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

                var outfitAnalyses =
                    outfitAnalysisRepository.GetAll(userId);

                var model = new List<OutfitHistoryViewModel>();

                foreach (var outfitAnalysis in outfitAnalyses)
                {
                    var feedback = DeserializeFeedback(
                        outfitAnalysis.Feedback);

                    var viewModel = new OutfitHistoryViewModel
                    {
                        Id = outfitAnalysis.Id,

                        ImageUrl =
                            cloudinaryService.GetTransformedImageUrl(
                                outfitAnalysis.CloudinaryPublicId),

                        Occasion = outfitAnalysis.Occasion,

                        DateCreated = outfitAnalysis.DateCreated,

                        OverallRating = feedback.OverallRating,

                        Summary = feedback.Summary,

                        OutfitStyle = feedback.OutfitStyle
                    };

                    model.Add(viewModel);
                }

                return View(model);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Unable to retrieve outfit analysis history.");

                return StatusCode(
                    500,
                    "Your outfit history could not be loaded.");
            }
        }


        [HttpGet]
        public IActionResult Details(Guid id)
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

                var outfitAnalysis =
                    outfitAnalysisRepository.Get(id, userId);

                if (outfitAnalysis == null)
                {
                    return NotFound();
                }

                var feedback = DeserializeFeedback(
                    outfitAnalysis.Feedback);

                var model = new OutfitDetailsViewModel
                {
                    Id = outfitAnalysis.Id,

                    ImageUrl = outfitAnalysis.ImageUrl,

                    TransformedImageUrl =
                        cloudinaryService.GetTransformedImageUrl(
                            outfitAnalysis.CloudinaryPublicId),

                    Occasion = outfitAnalysis.Occasion,

                    DateCreated = outfitAnalysis.DateCreated,

                    Feedback = feedback
                };

                return View(model);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Unable to retrieve outfit analysis details.");

                return StatusCode(
                    500,
                    "The outfit analysis could not be loaded.");
            }
        }


        private FashionFeedbackViewModel DeserializeFeedback(
            string feedback)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result =
                JsonSerializer.Deserialize<FashionFeedbackViewModel>(
                    feedback,
                    options);

            if (result == null)
            {
                throw new InvalidOperationException(
                    "The stored fashion feedback is invalid.");
            }

            return result;
        }
    }
}