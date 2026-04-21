using HOGNetwork.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int DataPlanCount { get; set; }
    public int VoucherCount { get; set; }
    public int NotificationCount { get; set; }

    public async Task OnGetAsync()
    {
        DataPlanCount = await _context.DataPlans.CountAsync();
        VoucherCount = await _context.Vouchers.CountAsync();
        NotificationCount = await _context.Notifications.CountAsync();
    }
}
