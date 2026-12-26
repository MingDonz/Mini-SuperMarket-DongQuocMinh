using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CleanHouse.WinForms
{
    // Phiên làm việc dùng chung cho toàn bộ Form (Buổi 4).
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;
        // Admin / Cashier / Warehouse
        public static string CurrentRole { get; set; } = string.Empty;

        public static bool IsLoggedIn => !string.IsNullOrWhiteSpace(JwtToken);

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // HttpClient dùng chung, tự gắn Bearer token.
    // Port 7257 khớp profile https của MiniSupermarket.API (launchSettings.json).
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7257/api/")
        };

        public static HttpClient Client
        {
            get
            {
                _client.DefaultRequestHeaders.Authorization =
                    SessionManager.IsLoggedIn
                        ? new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken)
                        : null;
                return _client;
            }
        }

        public static async Task<bool> LoginAsync(string username, string password)
        {
            var response = await _client.PostAsJsonAsync(
                "auth/login", new { Username = username, Password = password });
            if (!response.IsSuccessStatusCode)
                return false;

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;
            SessionManager.JwtToken = root.GetProperty("token").GetString() ?? string.Empty;
            SessionManager.CurrentUsername =
                root.TryGetProperty("username", out var u) ? u.GetString() ?? username : username;
            SessionManager.CurrentFullName =
                root.TryGetProperty("fullName", out var f) ? f.GetString() ?? string.Empty : string.Empty;
            SessionManager.CurrentRole = root.GetProperty("role").GetString() ?? string.Empty;
            return true;
        }

        // Đọc message/errorDetail từ body lỗi của API để hiện cho người dùng.
        public static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
        {
            try
            {
                var body = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(body))
                    return $"Lỗi {(int)response.StatusCode} {response.ReasonPhrase}";

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (root.TryGetProperty("errorDetail", out var detail))
                    return detail.GetString() ?? body;
                if (root.TryGetProperty("message", out var message))
                    return message.GetString() ?? body;
                return body;
            }
            catch
            {
                return $"Lỗi {(int)response.StatusCode} {response.ReasonPhrase}";
            }
        }
    }
}
