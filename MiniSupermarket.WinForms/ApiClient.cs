using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClient
{
    private static readonly Lazy<HttpClient> Client = new(CreateClient);

    public static string BaseUrl => Environment.GetEnvironmentVariable("MINISUPERMARKET_API_URL")
        ?? "https://localhost:7123/api/";

    public static async Task<LoginSession> LoginAsync(string username, string password)
    {
        using var response = await Client.Value.PostAsJsonAsync("auth/login", new { username, password });
        await EnsureSuccessAsync(response, requiresToken: false);
        var session = await response.Content.ReadFromJsonAsync<LoginSession>();
        if (session is not { Success: true, Role: "Admin" or "Cashier" or "Warehouse" } || string.IsNullOrWhiteSpace(session.Token))
        {
            throw new ApiException("API trả về thông tin phiên đăng nhập không hợp lệ.");
        }

        return session;
    }

    public static async Task<T> GetAsync<T>(string path)
    {
        using var response = await SendAuthorizedAsync(HttpMethod.Get, path);
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new ApiException("API trả về dữ liệu rỗng.");
    }

    public static async Task PutAsync(string path, object body)
    {
        using var response = await SendAuthorizedAsync(HttpMethod.Put, path, JsonContent.Create(body));
    }

    public static async Task<List<T>> GetListAsync<T>(string resource, string keyword)
    {
        // Mã hóa từ khóa để chữ có dấu, khoảng trắng và dấu & đi đúng trong query string.
        string path = keyword.Length == 0 ? resource : $"{resource}/search?keyword={Uri.EscapeDataString(keyword)}";
        using var response = await SendAuthorizedAsync(HttpMethod.Get, path);
        return await response.Content.ReadFromJsonAsync<List<T>>() ?? [];
    }

    public static async Task<Receipt> CheckoutAsync(object body)
    {
        using var response = await SendAuthorizedAsync(HttpMethod.Post, "checkout", JsonContent.Create(body));
        return await response.Content.ReadFromJsonAsync<Receipt>()
            ?? throw new ApiException("Thiếu thông tin hóa đơn. Kiểm tra giao dịch trước khi bán lại.");
    }

    internal record Receipt(int OrderId, string OrderCode, decimal FinalAmount, int RewardPointsAdded);

    public static async Task CreateAsync<T>(string resource, T item)
    {
        using var response = await SendAuthorizedAsync(HttpMethod.Post, resource, JsonContent.Create(item));
    }

    public static async Task UpdateAsync<T>(string resource, int id, T item)
    {
        using var response = await SendAuthorizedAsync(HttpMethod.Put, $"{resource}/{id}", JsonContent.Create(item));
    }

    public static async Task DeleteAsync(string resource, int id)
    {
        using var response = await SendAuthorizedAsync(HttpMethod.Delete, $"{resource}/{id}");
    }

    private static async Task<HttpResponseMessage> SendAuthorizedAsync(HttpMethod method, string path, HttpContent? content = null)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };
        var token = SessionManager.JwtToken;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ApiException("Vui lòng đăng nhập để tiếp tục.", HttpStatusCode.Unauthorized);
        }

        // Gắn token riêng cho từng yêu cầu để phiên mới không dùng nhầm token cũ.
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await Client.Value.SendAsync(request);
        try
        {
            await EnsureSuccessAsync(response, requiresToken: true);
            return response;
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private static HttpClient CreateClient()
    {
        if (!Uri.TryCreate(BaseUrl.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var address)
            || address.Scheme is not ("http" or "https")
            || address.Query.Length > 0 || address.Fragment.Length > 0)
        {
            throw new ApiException("Địa chỉ API không hợp lệ. Kiểm tra biến MINISUPERMARKET_API_URL.");
        }

        if (address.Scheme == Uri.UriSchemeHttp && !address.IsLoopback)
        {
            throw new ApiException("API ngoài localhost cần dùng HTTPS.");
        }

        return new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = address,
            Timeout = TimeSpan.FromSeconds(8)
        };
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, bool requiresToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (requiresToken && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new ApiException("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", response.StatusCode);
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new ApiException("Tài khoản hiện tại không có quyền thực hiện thao tác này.", response.StatusCode);
        }

        ApiError? error = null;
        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiError>();
        }
        catch (JsonException)
        {
            // Nếu phản hồi lỗi không chứa JSON hợp lệ, hiển thị mã HTTP.
        }
        catch (NotSupportedException)
        {
            // Máy chủ có thể trả trang lỗi HTML thay cho JSON.
        }

        var message = error?.Message
            ?? error?.Errors?.Values.SelectMany(messages => messages).FirstOrDefault()
            ?? (response.StatusCode == HttpStatusCode.InternalServerError
                ? error?.Title : null)
            ?? $"Yêu cầu không thành công (HTTP {(int)response.StatusCode}).";

        throw new ApiException(message, response.StatusCode);
    }

    private sealed record ApiError(string? Message, string? Title, Dictionary<string, string[]>? Errors);
}

internal sealed class ApiException(string message, HttpStatusCode? statusCode = null) : Exception(message)
{
    public HttpStatusCode? StatusCode { get; } = statusCode;
}
