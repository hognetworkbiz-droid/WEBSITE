using HOGNetwork.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HOGNetwork.Pages.Paystack;

public class CallbackModel : PageModel
{
    private readonly IPaystackService _paystackService;

    public CallbackModel(IPaystackService paystackService)
    {
        _paystackService = paystackService;
    }

    public string Message { get; set; } = "Unable to verify payment at this time.";

    public async Task OnGetAsync(string? reference)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            Message = "No payment reference provided.";
            return;
        }

        var verified = await _paystackService.VerifyPaymentAsync(reference);
        Message = verified ? "Payment verified successfully. Thank you!" : "Payment could not be verified. Please contact support.";
    }
}
