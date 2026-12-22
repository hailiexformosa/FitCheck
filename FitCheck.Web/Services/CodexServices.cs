using FitCheck.Web.Models.Configuration;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Text.Json;

namespace FitCheck.Web.Services
{
    public class CodexService : ICodexService
    {
        private readonly CodexSettings codexSettings;
        private readonly IWebHostEnvironment webHostEnvironment;

        public CodexService(
            IOptions<CodexSettings> codexSettings,
            IWebHostEnvironment webHostEnvironment)
        {
            this.codexSettings = codexSettings.Value;
            this.webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> AnalyseOutfitAsync(
            IFormFile image, string occasion)
        {
            if (!File.Exists(codexSettings.ExecutablePath))
            {
                throw new InvalidOperationException(
                    "Codex executable could not be found.");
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

            if (!allowedOccasions.Contains(occasion))
            {
                throw new ArgumentException(
                    "Invalid occasion selected.");
            }

            var extension = Path.GetExtension(
                image.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new ArgumentException(
                    "Unsupported image format.");
            }

            var temporaryFolder = Path.Combine(
                Path.GetTempPath(),
                "FitCheck",
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(temporaryFolder);

            try
            {
                var imagePath = Path.Combine(
                    temporaryFolder, "outfit" + extension);

                var outputPath = Path.Combine(
                    temporaryFolder, "feedback.json");

                using (var stream = new FileStream(
                    imagePath, FileMode.CreateNew))
                {
                    await image.CopyToAsync(stream);
                }

                var promptPath = Path.Combine(
                    webHostEnvironment.ContentRootPath,
                    "Prompts",
                    "FashionAnalysisPrompt.txt");

                var prompt = await File.ReadAllTextAsync(
                    promptPath);

                prompt = prompt.Replace(
                    "{{OCCASION}}", occasion);

                var processStartInfo = new ProcessStartInfo
                {
                    FileName = codexSettings.ExecutablePath,
                    WorkingDirectory = temporaryFolder,

                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,

                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                processStartInfo.ArgumentList.Add("exec");

                processStartInfo.ArgumentList.Add(
                    "--skip-git-repo-check");

                processStartInfo.ArgumentList.Add("--sandbox");
                processStartInfo.ArgumentList.Add("read-only");

                processStartInfo.ArgumentList.Add("--ephemeral");

                processStartInfo.ArgumentList.Add(
                    "--ignore-user-config");

                processStartInfo.ArgumentList.Add("--ignore-rules");

                processStartInfo.ArgumentList.Add("--color");
                processStartInfo.ArgumentList.Add("never");

                processStartInfo.ArgumentList.Add(
                    "--output-last-message");

                processStartInfo.ArgumentList.Add(outputPath);

                processStartInfo.ArgumentList.Add("--image");
                processStartInfo.ArgumentList.Add(imagePath);

                processStartInfo.ArgumentList.Add("--");
                processStartInfo.ArgumentList.Add("-");

                using (var process = new Process())
                {
                    process.StartInfo = processStartInfo;

                    if (!process.Start())
                    {
                        throw new InvalidOperationException(
                            "Codex could not be started.");
                    }

                    var standardOutput =
                        process.StandardOutput.ReadToEndAsync();

                    var standardError =
                        process.StandardError.ReadToEndAsync();

                    using (var cancellationTokenSource =
                        new CancellationTokenSource(
                            TimeSpan.FromSeconds(
                                codexSettings.TimeoutSeconds)))
                    {
                        try
                        {
                            await process.StandardInput.WriteAsync(
                                prompt.AsMemory(),
                                cancellationTokenSource.Token);

                            process.StandardInput.Close();

                            await process.WaitForExitAsync(
                                cancellationTokenSource.Token);

                            await Task.WhenAll(
                                standardOutput,
                                standardError).WaitAsync(
                                    cancellationTokenSource.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            throw new TimeoutException(
                                "Codex analysis timed out.");
                        }
                        finally
                        {
                            if (!process.HasExited)
                            {
                                process.Kill(true);
                                await process.WaitForExitAsync();
                            }
                        }
                    }

                    if (process.ExitCode != 0)
                    {
                        throw new InvalidOperationException(
                            "Codex analysis failed.");
                    }
                }

                if (!File.Exists(outputPath))
                {
                    throw new InvalidOperationException(
                        "Codex did not return any feedback.");
                }

                var feedback = await File.ReadAllTextAsync(
                    outputPath);

                ValidateFeedback(feedback);

                return feedback;
            }
            finally
            {
                if (Directory.Exists(temporaryFolder))
                {
                    Directory.Delete(temporaryFolder, true);
                }
            }
        }

        private void ValidateFeedback(string feedback)
        {
            try
            {
                using (var document = JsonDocument.Parse(feedback))
                {
                    var root = document.RootElement;

                    if (root.ValueKind != JsonValueKind.Object)
                    {
                        throw new InvalidOperationException(
                            "Codex returned an invalid response.");
                    }

                    if (!root.TryGetProperty(
                        "overallRating", out var rating) ||
                        rating.ValueKind != JsonValueKind.Number ||
                        !rating.TryGetInt32(out var ratingValue) ||
                        ratingValue < 0 ||
                        ratingValue > 10)
                    {
                        throw new InvalidOperationException(
                            "Codex returned an invalid rating.");
                    }

                    var textProperties = new[]
                    {
                        "summary",
                        "outfitStyle",
                        "colourCoordination",
                        "occasionSuitability",
                        "finalVerdict"
                    };

                    foreach (var property in textProperties)
                    {
                        if (!root.TryGetProperty(
                            property, out var value) ||
                            value.ValueKind != JsonValueKind.String)
                        {
                            throw new InvalidOperationException(
                                "Codex returned incomplete feedback.");
                        }
                    }

                    if (string.IsNullOrWhiteSpace(
                        root.GetProperty("summary").GetString()))
                    {
                        throw new InvalidOperationException(
                            "Codex returned an empty summary.");
                    }

                    var arrayProperties = new[]
                    {
                        "recommendedAccessories",
                        "possibleImprovements",
                        "alternativeStylingIdeas"
                    };

                    foreach (var property in arrayProperties)
                    {
                        if (!root.TryGetProperty(
                            property, out var value) ||
                            value.ValueKind != JsonValueKind.Array)
                        {
                            throw new InvalidOperationException(
                                "Codex returned invalid recommendations.");
                        }

                        foreach (var item in value.EnumerateArray())
                        {
                            if (item.ValueKind != JsonValueKind.String ||
                                string.IsNullOrWhiteSpace(item.GetString()))
                            {
                                throw new InvalidOperationException(
                                    "Codex returned invalid feedback.");
                            }
                        }
                    }
                }
            }
            catch (JsonException)
            {
                throw new InvalidOperationException(
                    "Codex returned invalid JSON feedback.");
            }
        }
    }
}