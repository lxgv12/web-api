namespace Infrastructure.ApiClients;

public class UserService(HttpClient httpClient) : IUserService
{
    private readonly HttpClient _httpClient = httpClient;

    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<User>?> GetUsersAsync()
    {
        var response = await _httpClient.GetAsync("https://jsonplaceholder.typicode.com/users");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<User>>(json, options);

        return users;
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"https://jsonplaceholder.typicode.com/users/{id}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<User>(json, options);

        return user; 
    }
}
