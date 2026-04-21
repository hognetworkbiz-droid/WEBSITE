namespace HOGNetwork.Services;

public interface IOmAndaControllerClient
{
    Task<string?> GenerateVoucherAsync(string planId);
    Task<string?> GetVoucherStatusAsync(string voucherCode);
    Task<bool> SyncVouchersAsync();
}
