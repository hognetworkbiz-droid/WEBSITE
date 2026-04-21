using HOGNetwork.Data;
using HOGNetwork.Models;
using HOGNetwork.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Payment;

public class CheckoutModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IPaystackService _paystackService;

    public CheckoutModel(ApplicationDbContext context, IPaystackService paystackService)
    {
        _context = context;
        _paystackService = paystackService;
    }

    [BindProperty]
    public int SelectedPlanId { get; set; }
    [BindProperty]
    public string Email { get; set; } = string.Empty;

    public List<SelectListItem> PlanOptions { get; set; } = new();
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        await LoadPlansAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPlansAsync();

        if (SelectedPlanId <= 0 || string.IsNullOrWhiteSpace(Email))
        {
            Message = "Please select a plan and enter your email.";
            return Page();
        }

        var plan = await _context.DataPlans.FindAsync(SelectedPlanId);
        if (plan == null)
        {
            Message = "Selected plan not found.";
            return Page();
        }

        var settings = await _context.AdminSettings.AsNoTracking().FirstOrDefaultAsync();
        var callbackUrl = settings?.PaystackCallbackUrl;
        if (string.IsNullOrWhiteSpace(callbackUrl))
        {
            callbackUrl = Url.Page("/Paystack/Callback", null, null, Request.Scheme);
        }

        var response = await _paystackService.InitializePaymentAsync(Email.Trim(), plan.DiscountPrice ?? plan.Price, callbackUrl);
        if (response == null || response.Data == null || string.IsNullOrEmpty(response.Data.AuthorizationUrl))
        {
            Message = "Unable to initialize payment. Please try again later.";
            return Page();
        }

        return Redirect(response.Data.AuthorizationUrl);
    }

    private async Task LoadPlansAsync()
    {
        var plans = await _context.DataPlans.AsNoTracking().ToListAsync();
        PlanOptions = plans.OrderBy(p => p.Price)
            .Select(p => new SelectListItem(p.Name + " - ₦" + p.Price, p.Id.ToString()))
            .ToList();
    }
}
