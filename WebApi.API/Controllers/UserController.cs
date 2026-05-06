[ApiController]
[Route("api/[controller]")]
public class UserController(GetUsersUseCase getUsersUseCase, GetUserByIdUseCase getUserByIdUseCase) : ControllerBase
{
    private readonly GetUsersUseCase _getUsersUseCase = getUsersUseCase;
    private readonly GetUserByIdUseCase _getUserByIdUseCase = getUserByIdUseCase;

    [HttpGet]
    [EnableRateLimiting("per-ip")]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        var users = await _getUsersUseCase.ExecuteAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    [EnableRateLimiting("per-ip")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _getUserByIdUseCase.ExecuteAsync(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }
}