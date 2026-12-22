namespace FitCheck.Web.Models.Configuration
{
    public class CodexSettings
    {
        public string ExecutablePath { get; set; } = string.Empty;

        public int TimeoutSeconds { get; set; } = 180;
    }
}