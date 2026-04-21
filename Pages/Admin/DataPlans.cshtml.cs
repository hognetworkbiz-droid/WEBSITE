using HOGNetwork.Data;
using HOGNetwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class DataPlansModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DataPlansModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public DataPlan NewPlan { get; set; } = new();

    public List<DataPlan> DataPlans { get; set; } = new();

    public async Task OnGetAsync()
    {
        DataPlans = await _context.DataPlans.AsNoTracking().ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        _context.DataPlans.Add(NewPlan);
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }
}
