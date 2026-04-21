using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HOGNetwork.Pages;

public class ErrorModel : PageModel
{
    public string RequestId { get; set; } = string.Empty;
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
    }
}
