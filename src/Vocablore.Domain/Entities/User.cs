namespace Vocablore.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = stri`ng.Empty;
    public string Name { get; set; } = string.Empty;
    public double AvgScore { get; set; } = 0;
    public int TotalGamesPlayed { get; set; } = 0;

    // Navigation
    public ICollection<Word> Words { get; set; } = [];
}
