using Vocablore.Application.DTOs;
using Vocablore.Shared.Common;

namespace Vocablore.Application.Interfaces;

public interface IUserService
{
    /// <summary>
    /// Finds or creates a user from a Google ID token payload.
    /// Returns the UserDto on success.
    /// </summary>
    Task<Result<UserDto>> FindOrCreateAsync(string email, string name, CancellationToken ct = default);
    Task<Result<UserDto>> GetByIdAsync(Guid userId, CancellationToken ct = default);
}
