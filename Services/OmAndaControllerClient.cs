using HOGNetwork.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace HOGNetwork.Services;

public class OmAndaControllerClient : IOmAndaControllerClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;
    private readonly string? _clientId;
    private readonly string? _clientSecret;
    private readonly string _tokenEndpoint;
    private readonly bool _useOAuth;
    private string? _accessToken;
    private DateTimeOffset _accessTokenExpiry;

    public OmAndaControllerClient(HttpClient httpClient, IConfiguration configuration, ApplicationDbContext context)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _context = context;

        var settings = _context.AdminSettings.AsNoTracking().FirstOrDefault();

        var baseUrl = settings?.Oc300ControllerUrl?.Trim();
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = _configuration["OmAndaController:BaseUrl"] ?? string.Empty;
        }

        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        _clientId = settings?.Oc300ClientId?.Trim();
        _clientSecret = settings?.Oc300ClientSecret?.Trim();
        if (string.IsNullOrWhiteSpace(_clientId) || string.IsNullOrWhiteSpace(_clientSecret))
        {
            _clientId = _configuration["OmAndaController:ClientId"];
            _clientSecret = _configuration["OmAndaController:ClientSecret"];
        }

        _tokenEndpoint = settings?.Oc300TokenEndpoint?.Trim() ?? _configuration["OmAndaController:TokenEndpoint"] ?? "/oauth/token";
        _useOAuth = !string.IsNullOrWhiteSpace(_clientId) && !string.IsNullOrWhiteSpace(_clientSecret);

        if (!_useOAuth)
        {
            var username = _configuration["OmAndaController:Username"] ?? string.Empty;
            var password = _configuration["OmAndaController:Password"] ?? string.Empty;
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                var authToken = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{username}:{password}"));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);
            }
        }
    }

    public async Task<string?> GenerateVoucherAsync(string planId)
    {
        if (string.IsNullOrWhiteSpace(planId) || _httpClient.BaseAddress == null)
        {
            return "Unable to send request: controller URL is not configured.";
        }

        await EnsureOAuthTokenAsync();

        var request = new { planId };
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/v1/vouchers/generate", request);
            if (!response.IsSuccessStatusCode)
            {
                return $"Controller error: {response.StatusCode}";
            }

            var result = await response.Content.ReadFromJsonAsync<ControllerVoucherResponse>();
            return result?.Code;
        }
        catch (Exception ex)
        {
            return $"Controller request failed: {ex.Message}";
        }
    }

    public async Task<string?> GetVoucherStatusAsync(string voucherCode)
    {
        if (string.IsNullOrWhiteSpace(voucherCode) || _httpClient.BaseAddress == null)
        {
            return "Unable to send request: controller URL is not configured.";
        }

        await EnsureOAuthTokenAsync();
        try
        {
            var response = await _httpClient.GetAsync($"/v1/vouchers/{Uri.EscapeDataString(voucherCode)}");
            if (!response.IsSuccessStatusCode)
            {
                return $"Controller error: {response.StatusCode}";
            }

            var result = await response.Content.ReadFromJsonAsync<ControllerVoucherStatusResponse>();
            if (result == null)
            {
                return "Unable to parse voucher status response.";
            }

            return $"Code: {result.Code}, Status: {result.Status}, Plan: {result.PlanId}, Expires: {result.ExpiresAt:g}";
        }
        catch (Exception ex)
        {
            return $"Controller request failed: {ex.Message}";
        }
    }

    public async Task<bool> SyncVouchersAsync()
    {
        if (_httpClient.BaseAddress == null)
        {
            return false;
        }

        await EnsureOAuthTokenAsync();
        try
        {
            var response = await _httpClient.GetAsync("/v1/vouchers");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private async Task EnsureOAuthTokenAsync()
    {
        if (!_useOAuth || string.IsNullOrWhiteSpace(_clientId) || string.IsNullOrWhiteSpace(_clientSecret))
        {
            return;
        }

        if (!string.IsNullOrEmpty(_accessToken) && _accessTokenExpiry > DateTimeOffset.UtcNow.AddMinutes(1))
        {
            return;
        }

        var tokenRequest = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("client_id", _clientId),
            new KeyValuePair<string, string>("client_secret", _clientSecret)
        });

        try
        {
            var tokenResponse = await _httpClient.PostAsync(_tokenEndpoint, tokenRequest);
            if (!tokenResponse.IsSuccessStatusCode)
            {
                return;
            }

            var tokenResult = await tokenResponse.Content.ReadFromJsonAsync<OAuthTokenResponse>();
            if (tokenResult?.AccessToken == null)
            {
                return;
            }

            _accessToken = tokenResult.AccessToken;
            _accessTokenExpiry = DateTimeOffset.UtcNow.AddSeconds(tokenResult.ExpiresIn ?? 3600);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        }
        catch
        {
            return;
        }
    }
}

public record ControllerVoucherResponse(string Code, string PlanId, DateTime ExpiresAt);
public record ControllerVoucherStatusResponse(string Code, string Status, string PlanId, DateTime ExpiresAt);
public record OAuthTokenResponse(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("expires_in")] int? ExpiresIn);
