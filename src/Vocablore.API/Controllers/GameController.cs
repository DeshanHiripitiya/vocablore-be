using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vocablore.Application.DTOs;
using Vocablore.Application.Interfaces;
using Vocablore.Shared.Common;

namespace Vocablore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;
    private readonly IUserService _userService;

    public GameController(IGameService gameService, IUserService userService)
    {
        _gameService = gameService;
        _userService = userService;
    }

    [HttpPost("words")]
    [ProducesResponseType(typeof(IEnumerable<WordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGameWords([FromBody] GetGameWordsRequest request, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _gameService.GetGameWordsAsync(userId, request.ExcludeIds, request.Limit, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("record-correct/{wordId:guid}")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordCorrectAnswer(Guid wordId, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _gameService.RecordCorrectAnswerAsync(userId, wordId, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost("record-wrong/{wordId:guid}")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordWrongAnswer(Guid wordId, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _gameService.RecordWrongAnswerAsync(userId, wordId, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost("finish-session")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> FinishSession([FromBody] FinishSessionRequest request, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _gameService.FinishSessionAsync(userId, request.CorrectAnswers, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    // ── Private helpers ──────────────────────────────────────────────────────
    private async Task<Guid> GetCurrentUserIdAsync(CancellationToken ct)
    {
        var email = User.Claims.FirstOrDefault(c => c.Type.Contains("email", StringComparison.OrdinalIgnoreCase))?.Value;
        if (string.IsNullOrWhiteSpace(email)) return Guid.Empty;

        var name = User.Claims.FirstOrDefault(c => c.Type.Contains("name", StringComparison.OrdinalIgnoreCase))?.Value ?? email;
        var result = await _userService.FindOrCreateAsync(email, name, ct);
        return result.IsSuccess ? result.Value!.Id : Guid.Empty;
    }
}

public record GetGameWordsRequest(IEnumerable<Guid>? ExcludeIds = null, int Limit = 10);
public record FinishSessionRequest(int CorrectAnswers);
