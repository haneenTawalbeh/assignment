namespace TruckTrack.Infra.Settings
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "TruckTrack";

        // Base URL of the Angular public trip tracking page.
        public string TrackingBaseUrl { get; set; } = string.Empty;

        // Base URL of the Angular password reset page.
        public string ResetPasswordBaseUrl { get; set; } = string.Empty;
    }
}