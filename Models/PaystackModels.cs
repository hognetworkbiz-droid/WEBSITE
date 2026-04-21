using System.Text.Json.Serialization;

namespace HOGNetwork.Models;

public class PaystackInitializeRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("callback_url")]
    public string CallbackUrl { get; set; } = string.Empty;
}

public class PaystackInitializeResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public PaystackInitializeData? Data { get; set; }
}

public class PaystackInitializeData
{
    [JsonPropertyName("authorization_url")]
    public string? AuthorizationUrl { get; set; }

    [JsonPropertyName("reference")]
    public string? Reference { get; set; }
}

public class PaystackVerifyResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public PaystackVerifyData? Data { get; set; }
}

public class PaystackVerifyData
{
    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("reference")]
    public string? Reference { get; set; }

    [JsonPropertyName("customer")]
    public PaystackCustomer? Customer { get; set; }
}

public class PaystackCustomer
{
    [JsonPropertyName("email")]
    public string? Email { get; set; }
}

public class PaystackTransactionListResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("data")]
    public List<PaystackVerifyData>? Data { get; set; }
}
