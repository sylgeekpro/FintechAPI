using FINTECH.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class LoginModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ITokenService _tokenService;

    public LoginModel(IHttpClientFactory httpClientFactory, ITokenService tokenService)
    {
        _httpClientFactory = httpClientFactory;
        _tokenService = tokenService;
    }

    [BindProperty]
    public LoginDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrEmpty(Input?.Username) || string.IsNullOrEmpty(Input?.Password))
        {
            ErrorMessage = "Username and Password are required.";
            return Page();
        }

        var client = _httpClientFactory.CreateClient("FintechApi");

        // Ensure camelCase serialization like Swagger
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        var content = new StringContent(
            JsonSerializer.Serialize(Input, options),
            Encoding.UTF8,
            "application/json");

        // Match Swagger endpoint exactly!
        var response = await client.PostAsync("api/auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ErrorMessage = $"Login failed: {response.StatusCode} - {error}";
            return Page();
        }

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        string? token = null;
        if (doc.RootElement.TryGetProperty("token", out var t))
            token = t.GetString();
        else if (doc.RootElement.TryGetProperty("accessToken", out var at))
            token = at.GetString();
        else if (doc.RootElement.TryGetProperty("jwt", out var jwt))
            token = jwt.GetString();

        if (string.IsNullOrEmpty(token))
        {
            ErrorMessage = "Login failed: token not found in response.";
            return Page();
        }

        // Save token
        _tokenService.SetToken(token);

        return RedirectToPage("/Home");
    }
}

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

