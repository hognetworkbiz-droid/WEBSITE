using HOGNetwork.Models;

namespace HOGNetwork.Services;

public interface IPaystackService
{
    Task<PaystackInitializeResponse?> InitializePaymentAsync(string email, decimal amount, string callbackUrl);
    Task<bool> VerifyPaymentAsync(string reference);
    Task<bool> SyncTransactionsAsync();
}
