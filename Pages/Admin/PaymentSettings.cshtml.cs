using HOGNetwork.Data;
using HOGNetwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class PaymentSettingsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public PaymentSettingsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public AdminSetting AdminSettings { get; set; } = new();
    [BindProperty]
    public PaystackConfig Paystack { get; set; } = new();
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        var existing = await _context.AdminSettings.AsNoTracking().FirstOrDefaultAsync();
        if (existing != null)
        {
            AdminSettings = existing;
            Paystack = new PaystackConfig
            {
                PublicKey = existing.PaystackPublicKey ?? string.Empty,
                SecretKey = existing.PaystackSecretKey ?? string.Empty,
                WebhookSecret = existing.PaystackWebhookSecret ?? string.Empty,
                CallbackUrl = existing.PaystackCallbackUrl ?? string.Empty,
            };
        }
        else
        {
            AdminSettings = new AdminSetting();
            Paystack = new PaystackConfig();
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _context.AdminSettings.FirstOrDefaultAsync();
        if (existing == null)
        {
            _context.AdminSettings.Add(AdminSettings);
        }
        else
        {
            existing.WhatsAppPhone = AdminSettings.WhatsAppPhone;
            existing.BankName = AdminSettings.BankName;
            existing.AccountNumber = AdminSettings.AccountNumber;
            existing.AccountName = AdminSettings.AccountName;
            existing.PaystackPublicKey = Paystack.PublicKey;
            existing.PaystackSecretKey = Paystack.SecretKey;
            existing.PaystackWebhookSecret = Paystack.WebhookSecret;
            existing.PaystackCallbackUrl = Paystack.CallbackUrl;
        }

        await _context.SaveChangesAsync();
        Message = "Payment and contact settings updated.";
        return Page();
    }
}

public class PaystackConfig
{
    public string PublicKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = string.Empty;
}
