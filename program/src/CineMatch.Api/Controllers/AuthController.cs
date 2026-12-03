using CineMatch.Api.DTOs;
using CineMatch.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CineMatch.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly JwtService _jwtService;

    public AuthController(
        AuthService authService,
        JwtService jwtService)
    {
        _authService = authService;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request)
    {
        var user = await _authService.RegisterAsync(
            request.Username,
            request.Email,
            request.Password);

        return Ok(user);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(
     LoginRequest request)
    {
        var success = await _authService
            .LoginAsync(
                request.Email,
                request.Password);

        if (!success)
        {
            return Unauthorized(
                new LoginResponse
                {
                    Success = false,
                    Message =
                        "Invalid email or password"
                });
        }

        var user = await _authService.GetUserAsync(request.Email);

        var token = _jwtService.GenerateToken(
            user!.Id,
            user.Username,
            user.Email);

        return Ok(new LoginResponse
        {
            Success = true,
            Message = "Login successful",
            Token = token
        });
    }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()

        {
            return Ok(new
            {

                User = User.Identity?.Name
            });
        }
    [HttpPut("profile/{id}")]
    public async Task<IActionResult> UpdateProfile(
    int id,
    UpdateProfileRequest request)
    {
        var user =
            await _authService
                .UpdateProfileAsync(
                    id,
                    request.Username);

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpDelete("account/{id}")]
    public async Task<IActionResult> DeleteAccount(
    int id)
    {
        var deleted =
            await _authService
                .DeleteAccountAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }


}
