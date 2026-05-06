namespace WebApi.Application.UseCases.User;

public class GetUserByIdUseCase(IUserService userService, IMapper mapper)
{
    private readonly IUserService _userService = userService;
    private readonly IMapper _mapper = mapper;

    public async Task<UserDto?> ExecuteAsync(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        return _mapper.Map<UserDto?>(user);
    }
}