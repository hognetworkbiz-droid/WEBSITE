namespace HOGNetwork.Models;

public class Voucher
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int DataPlanId { get; set; }
    public DataPlan? DataPlan { get; set; }
    public bool IsUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Source { get; set; }
}
