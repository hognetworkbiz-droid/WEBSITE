using HOGNetwork.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HOGNetwork.Pages;

public class CheckVoucherModel : PageModel
{
    private readonly IOmAndaControllerClient _controllerClient;

    public CheckVoucherModel(IOmAndaControllerClient controllerClient)
    {
        _controllerClient = controllerClient;
    }

    [BindProperty]
    public string VoucherCode { get; set; } = string.Empty;

    public string? StatusMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(VoucherCode))
        {
            StatusMessage = "Enter a voucher code to check.";
            return Page();
        }

        var status = await _controllerClient.GetVoucherStatusAsync(VoucherCode.Trim());
        StatusMessage = status ?? "Unable to retrieve voucher status. Please contact admin.";
        return Page();
    }
}
