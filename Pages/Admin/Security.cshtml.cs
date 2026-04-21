using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class SecurityModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;

    public SecurityModel(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    [BindProperty]
    public string CurrentEmail { get; set; } = string.Empty;
    [BindProperty]
    public string NewEmail { get; set; } = string.Empty;
    [BindProperty]
    public string NewPassword { get; set; } = string.Empty;
    public string? Message { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.FindByEmailAsync(CurrentEmail);
        if (user == null)
        {
            Message = "Admin account not found.";
            return Page();
        }

        if (!string.IsNullOrWhiteSpace(NewEmail) && NewEmail != user.Email)
        {
            user.Email = NewEmail;
            user.UserName = NewEmail;
        }

        if (!string.IsNullOrWhiteSpace(NewPassword))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var passwordResult = await _userManager.ResetPasswordAsync(user, token, NewPassword);
            if (!passwordResult.Succeeded)
            {
                Message = string.Join(" ", passwordResult.Errors.Select(e => e.Description));
                return Page();
            }
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (updateResult.Succeeded)
        {
            Message = "Credentials updated successfully.";
            return Page();
        }

        Message = string.Join(" ", updateResult.Errors.Select(e => e.Description));
        return Page();
    }
}
