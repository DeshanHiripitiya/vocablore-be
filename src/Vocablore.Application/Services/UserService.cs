using Vocablore.Application.DTOs;
using Vocablore.Application.Interfaces;
using Vocablore.Domain.Entities;
using Vocablore.Domain.Interfaces;
using Vocablore.Shared.Common;

namespace Vocablore.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;

    public UserService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<UserDto>> FindOrCreateAsync(string email, string name, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByEmailAsync(email, ct);

        if (user is null)
        {
            user = new User { Email = email, Name = name };
            await _uow.Users.AddAsync(user, ct);
            await _uow.SaveChangesAsync(ct);
        }

        return Result<UserDto>.Success(MapToDto(user));
    }

    public async Task<Result<UserDto>> GetByIdAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct);
        if (user is null)
            return Result<UserDto>.Failure(ErrorCodes.NotFound);

        return Result<UserDto>.Success(MapToDto(user));
    }

    private static UserDto MapToDto(User u) => new(u.Id, u.Email, u.Name, u.AvgScore, u.TotalGamesPlayed, u.CreatedAt);
}
