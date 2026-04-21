using HOGNetwork.Data;
using HOGNetwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class NotificationsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public NotificationsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Notification NewNotification { get; set; } = new();

    public List<Notification> Notifications { get; set; } = new();
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        Notifications = await _context.Notifications.OrderByDescending(n => n.CreatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        _context.Notifications.Add(NewNotification);
        await _context.SaveChangesAsync();
        Message = "Notification published.";
        NewNotification = new Notification { IsActive = true };
        await OnGetAsync();
        return Page();
    }
}
