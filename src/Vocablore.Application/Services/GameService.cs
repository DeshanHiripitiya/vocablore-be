using Vocablore.Application.DTOs;
using Vocablore.Application.Interfaces;
using Vocablore.Domain.Entities;
using Vocablore.Domain.Interfaces;
using Vocablore.Shared.Common;

namespace Vocablore.Application.Services;

public class GameService : IGameService
{
    private readonly IUnitOfWork _uow;

    public GameService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<IEnumerable<WordDto>>> GetGameWordsAsync(Guid userId, IEnumerable<Guid>? excludeIds = null, int limit = 10, CancellationToken ct = default)
    {
        var activeWords = await _uow.Words.GetActiveWordsByUserIdAsync(userId, ct);
        
        if (excludeIds != null && excludeIds.Any())
        {
            activeWords = activeWords.Where(w => !excludeIds.Contains(w.Id));
        }

        var selectedWords = activeWords
            .OrderBy(w => Guid.NewGuid()) // Random shuffle
            .Take(limit)
            .ToList();

        return Result<IEnumerable<WordDto>>.Success(selectedWords.Select(MapToDto));
    }

    public async Task<Result<WordDto>> RecordCorrectAnswerAsync(Guid userId, Guid wordId, CancellationToken ct = default)
    {
        var word = await _uow.Words.GetByIdAndUserIdAsync(wordId, userId, ct);
        if (word == null)
            return Result<WordDto>.Failure(ErrorCodes.NotFound);

        word.Weight -= 1;
        if (word.Weight <= 0)
        {
            word.Weight = 0;
            word.IsMastered = true;
        }

        word.UpdatedAt = DateTime.UtcNow;
        await _uow.Words.UpdateAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<WordDto>.Success(MapToDto(word));
    }

    public async Task<Result<WordDto>> RecordWrongAnswerAsync(Guid userId, Guid wordId, CancellationToken ct = default)
    {
        var word = await _uow.Words.GetByIdAndUserIdAsync(wordId, userId, ct);
        if (word == null)
            return Result<WordDto>.Failure(ErrorCodes.NotFound);

        word.Weight = 5;
        word.IsMastered = false;
        word.UpdatedAt = DateTime.UtcNow;

        await _uow.Words.UpdateAsync(word, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<WordDto>.Success(MapToDto(word));
    }

    public async Task<Result<UserDto>> FinishSessionAsync(Guid userId, int correctAnswers, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct);
        if (user == null)
            return Result<UserDto>.Failure(ErrorCodes.NotFound);

        double newAvgScore = ((user.AvgScore * user.TotalGamesPlayed) + correctAnswers) / (user.TotalGamesPlayed + 1);
        user.AvgScore = newAvgScore;
        user.TotalGamesPlayed += 1;

        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<UserDto>.Success(MapToUserDto(user));
    }

    private static WordDto MapToDto(Word w) => new(
        w.Id, w.UserId, w.WordText, w.Meaning, w.Example, w.Weight, w.IsMastered, w.IsDeleted, w.CreatedAt, w.UpdatedAt
    );
    private static UserDto MapToUserDto(User u) => new(
        u.Id, u.Email, u.Name, u.AvgScore, u.TotalGamesPlayed, u.CreatedAt
    );
}
