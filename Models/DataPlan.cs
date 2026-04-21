namespace HOGNetwork.Models;

public class DataPlan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public string Validity { get; set; } = string.Empty;
    public string UploadSpeed { get; set; } = string.Empty;
    public string DownloadSpeed { get; set; } = string.Empty;
    public int DeviceCount { get; set; }
    public bool ShowSpeedOnCard { get; set; }
    public string? PaymentLink { get; set; }
    public string? ControllerPlanId { get; set; }
}
