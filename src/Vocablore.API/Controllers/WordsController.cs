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
public class WordsController : ControllerBase
{
    private readonly IWordService _wordService;
    private readonly IUserService _userService;

    public WordsController(IWordService wordService, IUserService userService)
    {
        _wordService = wordService;
        _userService = userService;
    }

    // GET /api/words
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<WordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWords(CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.GetActiveWordsAsync(userId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // POST /api/words
    [HttpPost]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWord([FromBody] CreateWordRequest request, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.CreateWordAsync(userId, request, ct);
        if (result.IsFailure) return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetWords), result.Value);
    }

    // PUT /api/words/{id}
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateWord(Guid id, [FromBody] UpdateWordRequest request, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.UpdateWordAsync(userId, id, request, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    // DELETE /api/words/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteWord(Guid id, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.DeleteWordAsync(userId, id, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return NoContent();
    }

    // PATCH /api/words/{id}/mastered
    [HttpPatch("{id:guid}/mastered")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkMastered(Guid id, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.MarkMasteredAsync(userId, id, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    // PATCH /api/words/{id}/unmaster
    [HttpPatch("{id:guid}/unmaster")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UnmasterWord(Guid id, CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.UnmasterWordAsync(userId, id, ct);
        if (result.IsFailure)
            return result.Error == ErrorCodes.NotFound ? NotFound() : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    // GET /api/words/mastered
    [HttpGet("mastered")]
    [ProducesResponseType(typeof(IEnumerable<WordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMasteredWords(CancellationToken ct)
    {
        var userId = await GetCurrentUserIdAsync(ct);
        if (userId == Guid.Empty) return Unauthorized();

        var result = await _wordService.GetMasteredWordsAsync(userId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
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
