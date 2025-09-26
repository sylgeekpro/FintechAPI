using FINTECH.Model;
using FINTECH.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

//[Authorize(Roles = "Admin")]
public class UsersAdminModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ITokenService _tokenService;

    public List<User> Users { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    [BindProperty]
    public User NewUser { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    public UsersAdminModel(IHttpClientFactory httpClientFactory, ITokenService tokenService)
    {
        _httpClientFactory = httpClientFactory;
        _tokenService = tokenService;
    }

    public async Task OnGetAsync()
    {
        await LoadUsersAsync();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        var client = GetAuthorizedClient();

        if (client == null)
        {
            ErrorMessage = "You are not logged in.";
            return Page();
        }
        // Ensure camelCase serialization like Swagger
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        var content = new StringContent(
            JsonSerializer.Serialize(NewUser, options),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsJsonAsync("/api/users", NewUser);

        if (response.IsSuccessStatusCode)
        {
            SuccessMessage = "User added successfully!";
            NewUser = new User(); // reset form
        }
        else
        {
            ErrorMessage = $"Failed to add user: {response.ReasonPhrase}";
        }

        await LoadUsersAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var client = GetAuthorizedClient();

        if (client == null)
        {
            ErrorMessage = "You are not logged in.";
            return Page();
        }

        var response = await client.DeleteAsync($"/api/users/{id}");

        if (response.IsSuccessStatusCode)
            SuccessMessage = "User deleted successfully!";
        else
            ErrorMessage = $"Failed to delete user: {response.ReasonPhrase}";

        await LoadUsersAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSearchAsync()
    {
        await LoadUsersAsync();
        return Page();
    }

    private HttpClient? GetAuthorizedClient()
    {
        var token = _tokenService.GetToken();
        if (string.IsNullOrEmpty(token)) return null;

        var client = _httpClientFactory.CreateClient("FintechApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private async Task LoadUsersAsync()
    {
        var client = GetAuthorizedClient();
        if (client == null)
        {
            Users = new List<User>();
            return;
        }

        try
        {
            Users = await client.GetFromJsonAsync<List<User>>("/api/users") ?? new List<User>();

            // Apply search filter
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                Users = Users
                    .Where(u => u.Username.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }
        catch
        {
            Users = new List<User>();
            ErrorMessage = "Failed to load users.";
        }
    }
}

