using System.ComponentModel.DataAnnotations;

namespace CSCI3110TermProject.Models.Entities;

public class Review
{
    public int Id { get; set; }

    [Required]
    public int MovieId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    
    [Range(1, 5)]
    public int Rating { get; set; }   // 1–5 stars

    [Required]
    [StringLength(1000)]
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Movie? Movie { get; set; }
}
