namespace Vocablore.Domain.Entities;

public class Word : BaseEntity
{
    public Guid UserId { get; set; }
    public string WordText { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public string? Example { get; set; }
    public int Weight { get; set; } = 5;
    public bool IsMastered { get; set; } = false;

    // Navigation
    public User User { get; set; } = null!;
}
