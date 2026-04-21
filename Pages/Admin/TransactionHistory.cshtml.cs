using HOGNetwork.Data;
using HOGNetwork.Models;
using HOGNetwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Pages.Admin;

[Authorize(Roles = "Admin")]
public class TransactionHistoryModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IPaystackService _paystackService;

    public TransactionHistoryModel(ApplicationDbContext context, IPaystackService paystackService)
    {
        _context = context;
        _paystackService = paystackService;
    }

    public List<TransactionRecord> Transactions { get; set; } = new();
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        Transactions = await _context.Transactions.OrderByDescending(t => t.CreatedAt).Take(100).ToListAsync();
    }

    public async Task<IActionResult> OnPostSyncPaystackAsync()
    {
        var success = await _paystackService.SyncTransactionsAsync();
        Message = success ? "Paystack transactions synchronized." : "Paystack sync failed.";
        await OnGetAsync();
        return Page();
    }
}
