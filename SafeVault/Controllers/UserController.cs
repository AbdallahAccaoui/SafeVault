using Microsoft.AspNetCore.Mvc;
using SafeVault.Security;
using SafeVault.Services;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{

    private readonly UserRepository _userRepository;

    public UserController(IConfiguration configuration)
    {
        // inject connection string from appsettings.json
        _userRepository = new UserRepository(configuration.GetConnectionString("DefaultConnection"));
    }
    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromForm] string username, [FromForm] string email)
    {
        try
        {
            var cleanUsername = InputSanitizer.SanitizeUsername(username);
            var cleanEmail = InputSanitizer.SanitizeEmail(email);

            // Save using parameterized queries ONLY
            // (shown in next section)
            await _userRepository.InsertUserAsync(cleanUsername, cleanEmail);

            return Ok(new
            {
                Username = cleanUsername,
                Email = cleanEmail
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
