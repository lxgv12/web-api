namespace WebApi.Application.Interfaces.Services;

public interface IUserService
{
    Task<List<User>?> GetUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
}