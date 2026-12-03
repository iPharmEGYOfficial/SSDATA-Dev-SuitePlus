using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Ssdata.Desktop.WinForms.Models;

namespace Ssdata.Desktop.WinForms.Services;

public sealed class ApiClientService : IDisposable
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public string BaseUrl { get; private set; }
    public UserSessionDto? Session { get; private set; }

    public ApiClientService(string baseUrl = "http://localhost:5198")
    {
        BaseUrl = baseUrl.TrimEnd('/');
        _http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl + "/"),
            Timeout = TimeSpan.FromSeconds(180)
        };
    }

    public void SetBaseUrl(string baseUrl)
    {
        BaseUrl = baseUrl.TrimEnd('/');
        _http.BaseAddress = new Uri(BaseUrl + "/");
    }

    public async Task<string> CheckHealthAsync(CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync("api/v1/health", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadAsStringAsync(ct);
    }

    public async Task<UserSessionDto> LoginAsync(string userId, string password, CancellationToken ct = default)
    {
        var payload = new { UserId = userId.Trim(), Password = password };
        using var resp = await _http.PostAsJsonAsync("api/v1/auth/login", payload, JsonOptions, ct);
        await EnsureSuccessAsync(resp, ct);

        var session = await resp.Content.ReadFromJsonAsync<UserSessionDto>(JsonOptions, ct)
                      ?? throw new InvalidOperationException("تعذر قراءة بيانات الجلسة من الخادم.");

        Session = session;
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
        return session;
    }

    public async Task<List<ItemCatalogDto>> GetItemsAsync(
        string? search = null,
        int page = 1,
        int pageSize = 100,
        CancellationToken ct = default)
    {
        var query = $"api/v1/items?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search))
            query += $"&search={Uri.EscapeDataString(search.Trim())}";

        using var resp = await _http.GetAsync(query, ct);
        await EnsureSuccessAsync(resp, ct);

        return await resp.Content.ReadFromJsonAsync<List<ItemCatalogDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<List<StockBalanceDto>> GetStockBalancesAsync(
        string branchCode,
        string storeCode,
        string? itemCode = null,
        CancellationToken ct = default)
    {
        var query = $"api/v1/stock/balances?branchCode={Uri.EscapeDataString(branchCode.Trim())}&storeCode={Uri.EscapeDataString(storeCode.Trim())}";
        if (!string.IsNullOrWhiteSpace(itemCode))
            query += $"&itemCode={Uri.EscapeDataString(itemCode.Trim())}";

        using var resp = await _http.GetAsync(query, ct);
        await EnsureSuccessAsync(resp, ct);

        return await resp.Content.ReadFromJsonAsync<List<StockBalanceDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<string> PostStockTransactionAsync(PostStockLineRequest request, CancellationToken ct = default)
    {
        using var resp = await _http.PostAsJsonAsync("api/v1/stock/transactions", request, JsonOptions, ct);
        await EnsureSuccessAsync(resp, ct);

        var body = await resp.Content.ReadAsStringAsync(ct);
        return string.IsNullOrWhiteSpace(body) ? "OK" : body.Trim('"');
    }

    public async Task CloseShiftAsync(CloseShiftRequest request, CancellationToken ct = default)
    {
        using var resp = await _http.PostAsJsonAsync("api/v1/shifts/close", request, JsonOptions, ct);
        await EnsureSuccessAsync(resp, ct);
    }

    public async Task<List<MonthlyOverviewDto>> GetMonthlyOverviewAsync(CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync("api/v1/reports/monthly-overview", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadFromJsonAsync<List<MonthlyOverviewDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<List<TopItemReportDto>> GetTopItemsAsync(int top = 30, CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync($"api/v1/reports/top-items?top={Math.Clamp(top, 1, 200)}", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadFromJsonAsync<List<TopItemReportDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<List<UserPerformanceDto>> GetUsersPerformanceAsync(CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync("api/v1/reports/users-performance", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadFromJsonAsync<List<UserPerformanceDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<List<CustomerSummaryDto>> GetCustomersSummaryAsync(int top = 30, CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync($"api/v1/reports/customers-summary?top={Math.Clamp(top, 1, 200)}", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadFromJsonAsync<List<CustomerSummaryDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<List<StockDiscrepancyDto>> GetStockDiscrepanciesAsync(int top = 30, CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync($"api/v1/stock/discrepancies?top={Math.Clamp(top, 1, 200)}", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadFromJsonAsync<List<StockDiscrepancyDto>>(JsonOptions, ct) ?? [];
    }

    public async Task<List<ExpiringStockDto>> GetExpiringStockAsync(int daysAhead = 90, int top = 30, CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync($"api/v1/stock/expiring?daysAhead={Math.Max(1, daysAhead)}&top={Math.Clamp(top, 1, 200)}", ct);
        await EnsureSuccessAsync(resp, ct);
        return await resp.Content.ReadFromJsonAsync<List<ExpiringStockDto>>(JsonOptions, ct) ?? [];
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage resp, CancellationToken ct)
    {
        if (resp.IsSuccessStatusCode)
            return;

        var details = await resp.Content.ReadAsStringAsync(ct);
        var message = string.IsNullOrWhiteSpace(details)
            ? $"فشل الطلب برمز الحالة {(int)resp.StatusCode} ({resp.ReasonPhrase})."
            : $"خطأ من الخادم ({(int)resp.StatusCode}): {details}";

        throw new HttpRequestException(message, null, resp.StatusCode);
    }

    public void Dispose() => _http.Dispose();
}