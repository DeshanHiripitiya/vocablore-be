using Vocablore.Application.DTOs;
using Vocablore.Application.Interfaces;
using Vocablore.Domain.Entities;
using Vocablore.Domain.Interfaces;
using Vocablore.Shared.Common;

namespace Vocablore.Application.Services;

public class WordService : IWordService
{
    private readonly IUnitOfWork _uow;

    public WordService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<IEnumerable<WordDto>>> GetActiveWordsAsync(Guid userId, CancellationToken ct = default)
    {
        var words = await _uow.Words.GetActiveWordsByUserIdAsync(userId, ct);
        return Result<IEnumerable<WordDto>>.Success(words.Select(MapToDto));
    }

    public async Task<Result<WordDto>> CreateWordAsync(Guid userId, CreateWordRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Word))
            return Result<WordDto>.Failure("Word is required.");

        if (string.IsNullOrWhiteSpace(request.Meaning))
            return Result<WordDto>.Failure("Meaning is required.");

        var word = new Word
        {
            UserId  = userId,
            WordText = request.Word.Trim(),
            Meaning  = request.Meaning.Trim(),
            Example  = request.Example?.Trim(),
            Weight   = 5,
            IsMastered = false,
        };

        await _uow.Words.AddAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<WordDto>.Success(MapToDto(word));
    }

    public async Task<Result<WordDto>> UpdateWordAsync(Guid userId, Guid wordId, UpdateWordRequest request, CancellationToken ct = default)
    {
        var word = await _uow.Words.GetByIdAndUserIdAsync(wordId, userId, ct);
        if (word is null)
            return Result<WordDto>.Failure(ErrorCodes.NotFound);

        if (request.Meaning is not null) word.Meaning = request.Meaning.Trim();
        if (request.Example is not null) word.Example = request.Example.Trim();
        word.UpdatedAt = DateTime.UtcNow;

        await _uow.Words.UpdateAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<WordDto>.Success(MapToDto(word));
    }

    public async Task<Result> DeleteWordAsync(Guid userId, Guid wordId, CancellationToken ct = default)
    {
        var word = await _uow.Words.GetByIdAndUserIdAsync(wordId, userId, ct);
        if (word is null)
            return Result.Failure(ErrorCodes.NotFound);

        word.IsDeleted = true;
        word.UpdatedAt = DateTime.UtcNow;
        await _uow.Words.UpdateAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result<WordDto>> MarkMasteredAsync(Guid userId, Guid wordId, CancellationToken ct = default)
    {
        var word = await _uow.Words.GetByIdAndUserIdAsync(wordId, userId, ct);
        if (word is null)
            return Result<WordDto>.Failure(ErrorCodes.NotFound);

        word.IsMastered = true;
        word.UpdatedAt = DateTime.UtcNow;
        await _uow.Words.UpdateAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<WordDto>.Success(MapToDto(word));
    }

    public async Task<Result<WordDto>> UnmasterWordAsync(Guid userId, Guid wordId, CancellationToken ct = default)
    {
        var word = await _uow.Words.GetByIdAndUserIdAsync(wordId, userId, ct);
        if (word is null)
            return Result<WordDto>.Failure(ErrorCodes.NotFound);

        word.IsMastered = false;
        word.Weight = 5; // Restore weight
        word.UpdatedAt = DateTime.UtcNow;
        await _uow.Words.UpdateAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<WordDto>.Success(MapToDto(word));
    }

    public async Task<Result<IEnumerable<WordDto>>> GetMasteredWordsAsync(Guid userId, CancellationToken ct = default)
    {
        var words = await _uow.Words.GetMasteredWordsByUserIdAsync(userId, ct);
        return Result<IEnumerable<WordDto>>.Success(words.Select(MapToDto));
    }

    // ── Private helpers ──────────────────────────────────────────────────────
    private static WordDto MapToDto(Word w) => new(
        w.Id,
        w.UserId,
        w.WordText,
        w.Meaning,
        w.Example,
        w.Weight,
        w.IsMastered,
        w.IsDeleted,
        w.CreatedAt,
        w.UpdatedAt
    );
}
