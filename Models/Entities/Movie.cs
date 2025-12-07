using System.ComponentModel.DataAnnotations;

namespace CSCI3110TermProject.Models.Entities;

public class Movie
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int ReleaseYear { get; set; }

    [Required]  
    [StringLength(1000)]
    public string? Description { get; set; }

    public string? PosterUrl { get; set; }
    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
    public ICollection<Review>? Reviews { get; set; } = new List<Review>();
}
