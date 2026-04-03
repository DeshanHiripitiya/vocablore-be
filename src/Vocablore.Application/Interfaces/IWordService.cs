using Vocablore.Application.DTOs;
using Vocablore.Shared.Common;

namespace Vocablore.Application.Interfaces;

public interface IWordService
{
    Task<Result<IEnumerable<WordDto>>> GetActiveWordsAsync(Guid userId, CancellationToken ct = default);
    Task<Result<WordDto>> CreateWordAsync(Guid userId, CreateWordRequest request, CancellationToken ct = default);
    Task<Result<WordDto>> UpdateWordAsync(Guid userId, Guid wordId, UpdateWordRequest request, CancellationToken ct = default);
    Task<Result> DeleteWordAsync(Guid userId, Guid wordId, CancellationToken ct = default);
    Task<Result<WordDto>> MarkMasteredAsync(Guid userId, Guid wordId, CancellationToken ct = default);
    Task<Result<WordDto>> UnmasterWordAsync(Guid userId, Guid wordId, CancellationToken ct = default);
    Task<Result<IEnumerable<WordDto>>> GetMasteredWordsAsync(Guid userId, CancellationToken ct = default);
}
