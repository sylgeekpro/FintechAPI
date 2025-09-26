using FINTECH.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class UsersModel : PageModel
{
    private readonly HttpClient _httpClient;
    public List<User> Users { get; set; }

    public UsersModel(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task OnGetAsync()
    {
        Users = await _httpClient.GetFromJsonAsync<List<User>>("https://localhost:7084/api/users");
    }
}
