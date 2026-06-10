using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            var token = await _authService.Login(dto);

            return Ok(new
            {
                Token = token
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Mensaje = ex.Message });
        }
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        try
        {
            var usuario = await _authService.Register(dto);

            return Ok(new
            {
                usuario.Id,
                usuario.Email
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Mensaje = ex.Message });
        }
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        return Ok(new
        {
            Mensaje = "Sesion cerrada correctamente"
        });
    }
}
