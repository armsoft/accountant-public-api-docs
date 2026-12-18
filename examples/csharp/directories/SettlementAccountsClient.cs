using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

/// <summary>
/// Client for the Settlement Accounts directory endpoints.
/// Settlement accounts return the full list from a plain GET, so there is no paging.
/// Base URL: https://api.armsoft.am/accountant/v1
/// </summary>
public class SettlementAccountsClient
{
    private readonly HttpClient _http;

    public SettlementAccountsClient(string apiKey, string language = "hy-AM")
    {
        _http = new HttpClient { BaseAddress = new Uri("https://api.armsoft.am/accountant/v1") };
        _http.DefaultRequestHeaders.Add("apiKey", apiKey);
        _http.DefaultRequestHeaders.Add("Accept-Language", language);
    }

    // -------------------------------------------------------------------------
    // GET /directories/settlementaccounts
    // -------------------------------------------------------------------------
    public async Task<JsonDocument> ListAsync(string? currency = null)
    {
        var url = string.IsNullOrWhiteSpace(currency)
            ? "directories/settlementaccounts"
            : $"directories/settlementaccounts?currency={Uri.EscapeDataString(currency)}";
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
    }

    // -------------------------------------------------------------------------
    // GET /directories/settlementaccounts/{code}
    // -------------------------------------------------------------------------
    public async Task<JsonElement?> GetAsync(string code)
    {
        var response = await _http.GetAsync($"directories/settlementaccounts/{Uri.EscapeDataString(code)}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return (await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync())).RootElement;
    }

    // -------------------------------------------------------------------------
    // POST /directories/settlementaccounts
    // -------------------------------------------------------------------------
    public async Task<JsonElement> CreateAsync(object settlementAccount)
    {
        var response = await _http.PostAsJsonAsync("directories/settlementaccounts", settlementAccount);
        if (response.StatusCode == HttpStatusCode.Conflict)
            throw new InvalidOperationException("A settlement account with that code already exists.");
        response.EnsureSuccessStatusCode();
        return (await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync())).RootElement;
    }

    // -------------------------------------------------------------------------
    // PUT /directories/settlementaccounts/{code}
    // -------------------------------------------------------------------------
    public async Task<JsonElement> UpdateAsync(string code, object settlementAccount)
    {
        var response = await _http.PutAsJsonAsync(
            $"directories/settlementaccounts/{Uri.EscapeDataString(code)}", settlementAccount);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new KeyNotFoundException($"Settlement account '{code}' not found.");
        response.EnsureSuccessStatusCode();
        return (await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync())).RootElement;
    }

    // -------------------------------------------------------------------------
    // DELETE /directories/settlementaccounts/{code}
    // -------------------------------------------------------------------------
    public async Task<bool> DeleteAsync(string code)
    {
        var response = await _http.DeleteAsync($"directories/settlementaccounts/{Uri.EscapeDataString(code)}");
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }
}

// =============================================================================
// Usage example
// =============================================================================
// var client = new SettlementAccountsClient("{your-api-key}");
// var accounts = await client.ListAsync(currency: "USD");
