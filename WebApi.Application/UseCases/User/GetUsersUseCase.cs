namespace WebApi.Application.UseCases.User;

public class GetUsersUseCase(IUserService userService, IMapper mapper)
{
    private readonly IUserService _userService = userService;
    private readonly IMapper _mapper = mapper;

    public async Task<List<UserDto>> ExecuteAsync()
    {
        var users = await _userService.GetUsersAsync();
        return _mapper.Map<List<UserDto>>(users);
    }
}