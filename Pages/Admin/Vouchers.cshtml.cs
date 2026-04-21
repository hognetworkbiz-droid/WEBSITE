using HOGNetwork.Data;
using HOGNetwork.Models;
using HOGNetwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class VouchersModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IOmAndaControllerClient _controllerClient;

    public VouchersModel(ApplicationDbContext context, IOmAndaControllerClient controllerClient)
    {
        _context = context;
        _controllerClient = controllerClient;
    }

    [BindProperty]
    public int SelectedPlanId { get; set; }
    [BindProperty]
    public string VoucherCodes { get; set; } = string.Empty;

    public List<Voucher> Vouchers { get; set; } = new();
    public List<SelectListItem> PlanOptions { get; set; } = new();
    public int TotalCount { get; set; }
    public int UsedCount { get; set; }
    public int AvailableCount { get; set; }
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        await LoadDataAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (SelectedPlanId <= 0 || string.IsNullOrWhiteSpace(VoucherCodes))
        {
            Message = "Select a plan and enter voucher codes.";
            await LoadDataAsync();
            return Page();
        }

        var plan = await _context.DataPlans.FindAsync(SelectedPlanId);
        if (plan == null)
        {
            Message = "Selected plan does not exist.";
            await LoadDataAsync();
            return Page();
        }

        var codes = VoucherCodes.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var code in codes)
        {
            _context.Vouchers.Add(new Voucher { Code = code.Trim(), DataPlanId = SelectedPlanId, IsUsed = false, Source = "Admin" });
        }

        await _context.SaveChangesAsync();
        Message = "Vouchers added successfully.";
        VoucherCodes = string.Empty;
        await LoadDataAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSyncFromControllerAsync()
    {
        var success = await _controllerClient.SyncVouchersAsync();
        Message = success ? "Controller vouchers synced successfully." : "Controller sync failed.";
        await LoadDataAsync();
        return Page();
    }

    private async Task LoadDataAsync()
    {
        PlanOptions = await _context.DataPlans.Select(p => new SelectListItem(p.Name, p.Id.ToString())).ToListAsync();
        Vouchers = await _context.Vouchers.Include(v => v.DataPlan).OrderByDescending(v => v.CreatedAt).Take(50).ToListAsync();
        TotalCount = await _context.Vouchers.CountAsync();
        UsedCount = await _context.Vouchers.CountAsync(v => v.IsUsed);
        AvailableCount = TotalCount - UsedCount;
    }
}
