using System.ComponentModel.DataAnnotations;

namespace CSCI3110TermProject.Models.Entities;

public class Actor
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
