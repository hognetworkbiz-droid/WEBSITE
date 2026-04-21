using HOGNetwork.Data;
using HOGNetwork.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HOGNetwork.Services;

public class PaystackService : IPaystackService
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public PaystackService(IHttpClientFactory clientFactory, IConfiguration configuration, ApplicationDbContext context)
    {
        _clientFactory = clientFactory;
        _configuration = configuration;
        _context = context;
    }

    public async Task<PaystackInitializeResponse?> InitializePaymentAsync(string email, decimal amount, string callbackUrl)
    {
        var client = CreateClient();
        var request = new PaystackInitializeRequest
        {
            Email = email,
            Amount = (int)(amount * 100),
            CallbackUrl = callbackUrl,
        };

        var response = await client.PostAsJsonAsync("transaction/initialize", request);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var payload = await response.Content.ReadFromJsonAsync<PaystackInitializeResponse>();
        return payload;
    }

    public async Task<bool> VerifyPaymentAsync(string reference)
    {
        var client = CreateClient();
        var response = await client.GetAsync($"transaction/verify/{reference}");
        if (!response.IsSuccessStatusCode) return false;

        var payload = await response.Content.ReadFromJsonAsync<PaystackVerifyResponse>();
        if (payload?.Data?.Status == "success")
        {
            _context.Transactions.Add(new TransactionRecord
            {
                Reference = reference,
                Email = payload.Data.Customer?.Email ?? string.Empty,
                Amount = payload.Data.Amount / 100m,
                Status = payload.Data.Status,
            });
            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }

    public async Task<bool> SyncTransactionsAsync()
    {
        try
        {
            var client = CreateClient();
            var response = await client.GetAsync("transaction?status=success");
            if (!response.IsSuccessStatusCode) return false;

            var payload = await response.Content.ReadFromJsonAsync<PaystackTransactionListResponse>();
            if (payload?.Data == null) return false;

            foreach (var tx in payload.Data)
            {
                if (!await _context.Transactions.AnyAsync(t => t.Reference == tx.Reference))
                {
                    _context.Transactions.Add(new TransactionRecord
                    {
                        Reference = tx.Reference,
                        Email = tx.Customer?.Email ?? string.Empty,
                        Amount = tx.Amount / 100m,
                        Status = tx.Status,
                        CreatedAt = DateTime.UtcNow,
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private HttpClient CreateClient()
    {
        var client = _clientFactory.CreateClient();
        client.BaseAddress = new Uri("https://api.paystack.co/");
        var secret = _configuration["Paystack:SecretKey"] ?? string.Empty;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        return client;
    }
}
