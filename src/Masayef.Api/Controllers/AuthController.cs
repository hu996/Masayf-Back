using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
namespace Masayef.Api.Controllers;
[ApiController]
[EnableRateLimiting("auth")]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService service;
    private readonly IGoogleAuthService googleAuthService;

    public AuthController(IAuthService service, IGoogleAuthService googleAuthService)
    {
        this.service = service;
        this.googleAuthService = googleAuthService;
    }
    [HttpPost("Register")]
    public async Task<IActionResult> Register(RegisterRequest request) { return Ok(await service.RegisterAsync(request)); }
    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginRequest request) { return Ok(await service.LoginAsync(request)); }
    [HttpPost("SocialLogin")]
    public async Task<IActionResult> SocialLogin(SocialLoginRequest request) { return Ok(await service.SocialLoginAsync(request)); }

    [HttpPost("GoogleLogin")]
    public async Task<IActionResult> GoogleLogin(GoogleLoginRequest request)
    {
        return Ok(await googleAuthService.GoogleLoginAsync(request));
    }
}
