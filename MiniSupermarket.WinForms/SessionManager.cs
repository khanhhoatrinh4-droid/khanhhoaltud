namespace MiniSupermarket.WinForms;

internal sealed record LoginSession(bool Success, string Token, string Role, string FullName, string Username);

internal static class SessionManager
{
    private static LoginSession? current;

    public static string? JwtToken => current?.Token;
    public static string? CurrentRole => current?.Role;

    public static string? FullName => current?.FullName;

    // Phiên chỉ tồn tại trong RAM của WinForms.
    public static void Start(LoginSession session) => current = session;
    public static void Clear() => current = null;
}
