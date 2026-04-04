using Vocablore.Application.DTOs;
using Vocablore.Shared.Common;

namespace Vocablore.Application.Interfaces;

public interface IGameService
{
    Task<Result<IEnumerable<WordDto>>> GetGameWordsAsync(Guid userId, IEnumerable<Guid>? excludeIds = null, int limit = 10, CancellationToken ct = default);
    Task<Result<WordDto>> RecordCorrectAnswerAsync(Guid userId, Guid wordId, CancellationToken ct = default);
    Task<Result<WordDto>> RecordWrongAnswerAsync(Guid userId, Guid wordId, CancellationToken ct = default);
    Task<Result<UserDto>> FinishSessionAsync(Guid userId, int correctAnswers, CancellationToken ct = default);
}
