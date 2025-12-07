using CSCI3110TermProject.Models.Entities;

namespace CSCI3110TermProject.Models.ViewModels
{
    public class MovieFormViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Genre> AllGenres { get; set; } = new();
        public List<Actor> AllActors { get; set; } = new();
        public List<int> SelectedGenreIds { get; set; } = new();
        public List<int> SelectedActorIds { get; set; } = new();
    }
}