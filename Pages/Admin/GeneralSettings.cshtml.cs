using HOGNetwork.Data;
using HOGNetwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class GeneralSettingsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public GeneralSettingsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public AdminSetting Settings { get; set; } = new();

    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        Settings = await _context.AdminSettings.AsNoTracking().FirstOrDefaultAsync() ?? new AdminSetting();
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
            _context.AdminSettings.Add(Settings);
        }
        else
        {
            existing.SiteName = Settings.SiteName;
            existing.LogoUrl = Settings.LogoUrl;
            existing.WifiConnectUrl = Settings.WifiConnectUrl;
            existing.ContactEmail = Settings.ContactEmail;
            existing.WhatsAppPhone = Settings.WhatsAppPhone;
            existing.ManualNotificationText = Settings.ManualNotificationText;
        }

        await _context.SaveChangesAsync();
        Message = "General settings updated successfully.";
        return Page();
    }
}
