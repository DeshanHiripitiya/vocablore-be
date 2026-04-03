using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vocablore.API.Services;
using Vocablore.Application.Interfaces;

namespace Vocablore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly TokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUserService userService, 
        TokenService tokenService,
        IConfiguration configuration)
    {
        _userService = userService;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    public class GoogleAuthRequest
    {
        public string IdToken { get; set; } = string.Empty;
    }

    [HttpPost("google-login")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.IdToken))
            return BadRequest("Token is required.");

        var clientId = _configuration["Google:ClientId"];
        
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                request.IdToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [clientId]
                });
        }
        catch (InvalidJwtException ex)
        {
            return Unauthorized($"Invalid Google token: {ex.Message}");
        }

        var email = payload.Email;
        var name = payload.Name ?? email ?? "User";

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest("Email claim missing in Google token.");

        // Provision user
        var result = await _userService.FindOrCreateAsync(email, name);
        if (result.IsFailure)
            return StatusCode(500, "User provisioning failed.");

        var user = result.Value;

        // Generate custom JWT
        var jwt = _tokenService.GenerateJwtToken(user);
        
        return Ok(new { Token = jwt, User = user });
    }
}
