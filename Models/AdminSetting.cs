namespace HOGNetwork.Models;

public class AdminSetting
{
    public int Id { get; set; }
    public string SiteName { get; set; } = "HOG Network";
    public string LogoUrl { get; set; } = "/images/logo.svg";
    public string WifiConnectUrl { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string WhatsAppPhone { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string ManualNotificationText { get; set; } = string.Empty;
    public string? PaystackPublicKey { get; set; }
    public string? PaystackSecretKey { get; set; }
    public string? PaystackWebhookSecret { get; set; }
    public string? PaystackCallbackUrl { get; set; }
    public string? Oc300ControllerUrl { get; set; }
    public string? Oc300ClientId { get; set; }
    public string? Oc300ClientSecret { get; set; }
    public string? Oc300TokenEndpoint { get; set; }
    public string? Oc300SiteName { get; set; }
}
