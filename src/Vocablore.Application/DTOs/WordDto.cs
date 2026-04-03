namespace Vocablore.Application.DTOs;

public record WordDto(
    Guid Id,
    Guid UserId,
    string Word,
    string Meaning,
    string? Example,
    int Weight,
    bool IsMastered,
    bool IsDeleted,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateWordRequest(
    string Word,
    string Meaning,
    string? Example
);

public record UpdateWordRequest(
    string? Meaning,
    string? Example
);

public record UserDto(
    Guid Id,
    string Email,
    string Name,
    double AvgScore,
    int TotalGamesPlayed,
    DateTime CreatedAt
);
