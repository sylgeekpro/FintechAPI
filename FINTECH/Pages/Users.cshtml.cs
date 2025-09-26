using FINTECH.Model;
using FINTECH.Service;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class UsersModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ITokenService _tokenService; // Service that stores/retrieves JWT

    public List<User> Users { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public UsersModel(IHttpClientFactory httpClientFactory, ITokenService tokenService)
    {
        _httpClientFactory = httpClientFactory;
        _tokenService = tokenService;
    }

    public async Task OnGetAsync()
    {
        var client = _httpClientFactory.CreateClient("FintechApi");

        // Retrieve token from service
        var token = _tokenService.GetToken();

        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            ErrorMessage = "You are not logged in. Please log in first.";
            return;
        }

        try
        {
            // Fetch users from API
            Users = await client.GetFromJsonAsync<List<User>>("/api/users")
                    ?? new List<User>();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            ErrorMessage = "Unauthorized: Your session may have expired. Please log in again.";
            Users = new List<User>();
        }
        catch (Exception ex)
        {
            // Generic fallback for other errors
            ErrorMessage = $"Error fetching users: {ex.Message}";
            Users = new List<User>();
        }
    }
}
