using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClient
{
    private static readonly Lazy<HttpClient> Client = new(CreateClient);

    public static string BaseUrl => Environment.GetEnvironmentVariable("MINISUPERMARKET_API_URL")
        ?? "https://localhost:7123/api/";

    public static async Task<List<T>> GetListAsync<T>(string resource, string keyword)
    {
        // Mã hóa từ khóa để chữ có dấu, khoảng trắng và dấu & đi đúng trong query string.
        string path = keyword.Length == 0 ? resource : $"{resource}/search?keyword={Uri.EscapeDataString(keyword)}";
        using var response = await Client.Value.GetAsync(path);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<List<T>>() ?? [];
    }

    public static async Task CreateAsync<T>(string resource, T item)
    {
        using var response = await Client.Value.PostAsJsonAsync(resource, item);
        await EnsureSuccessAsync(response);
    }

    public static async Task UpdateAsync<T>(string resource, int id, T item)
    {
        using var response = await Client.Value.PutAsJsonAsync($"{resource}/{id}", item);
        await EnsureSuccessAsync(response);
    }

    public static async Task DeleteAsync(string resource, int id)
    {
        using var response = await Client.Value.DeleteAsync($"{resource}/{id}");
        await EnsureSuccessAsync(response);
    }

    private static HttpClient CreateClient()
    {
        if (!Uri.TryCreate(BaseUrl.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var address)
            || address.Scheme is not ("http" or "https")
            || address.Query.Length > 0 || address.Fragment.Length > 0)
        {
            throw new ApiException("Địa chỉ API không hợp lệ. Kiểm tra biến MINISUPERMARKET_API_URL.");
        }

        return new HttpClient { BaseAddress = address, Timeout = TimeSpan.FromSeconds(8) };
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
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

        throw new ApiException(error?.Message ?? $"Yêu cầu không thành công (HTTP {(int)response.StatusCode}).");
    }

    private sealed record ApiError(string? Message);
}

internal sealed class ApiException(string message) : Exception(message);
