using HOGNetwork.Data;
using HOGNetwork.Models;
using HOGNetwork.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IOmAndaControllerClient _controllerClient;

    public IndexModel(ApplicationDbContext context, IOmAndaControllerClient controllerClient)
    {
        _context = context;
        _controllerClient = controllerClient;
    }

    public List<DataPlan> DataPlans { get; set; } = new();
    public List<Notification> Notifications { get; set; } = new();
    public AdminSetting? Settings { get; set; }
    [BindProperty] public string? ControllerMessage { get; set; }

    public async Task OnGetAsync()
    {
        Settings = await _context.AdminSettings.FirstOrDefaultAsync();
        DataPlans = await _context.DataPlans.AsNoTracking().ToListAsync();
        DataPlans = DataPlans.OrderBy(p => p.Price).ToList();
        Notifications = await _context.Notifications.Where(n => n.IsActive).OrderByDescending(n => n.CreatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostRequestVoucherAsync(int planId)
    {
        var plan = await _context.DataPlans.FindAsync(planId);
        if (plan == null)
        {
            ControllerMessage = "Data plan not found.";
            await OnGetAsync();
            return Page();
        }

        var voucherCode = await _controllerClient.GenerateVoucherAsync(plan.ControllerPlanId ?? plan.Name);
        if (string.IsNullOrEmpty(voucherCode))
        {
            ControllerMessage = "Unable to obtain a voucher from the controller. Please contact admin.";
        }
        else
        {
            ControllerMessage = $"Voucher generated: {voucherCode}";
        }

        await OnGetAsync();
        return Page();
    }
}
