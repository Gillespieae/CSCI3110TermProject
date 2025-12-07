namespace CSCI3110TermProject.Models.Entities;

public class WatchlistItem
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public int MovieId { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.UtcNow;

    
    public Movie? Movie { get; set; }
}
