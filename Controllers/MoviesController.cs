using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CSCI3110TermProject.Data;
using CSCI3110TermProject.Models.Entities;
using CSCI3110TermProject.Models.ViewModels;

namespace CSCI3110TermProject.Controllers
{
    /// <summary>
    /// Controls all CRUD operations for Movie entities.
    /// Includes movie creation, editing, deletion, details display,
    /// and relationships between Movies, Genres, Actors, and Reviews.
    /// </summary>
    [Authorize]
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructs a new MoviesController with the given database context.
        /// </summary>
        /// <param name="context">Application database context used for data access.</param>
        public MoviesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a list of all movies with their genres and actors.
        /// Accessible to anonymous (non-logged-in) users.
        /// </summary>
        /// <returns>View containing the list of movies.</returns>
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            ViewBag.Genres = await _context.Genres.ToListAsync();

            var movies = await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .ToListAsync();

            return View(movies);
        }

        /// <summary>
        /// Returns a filtered list of movies as JSON for AJAX calls.
        /// Can filter by search text and/or genre.
        /// </summary>
        /// <param name="search">Optional title search string.</param>
        /// <param name="genreId">Optional genre ID to filter by.</param>
        /// <returns>JSON list of movie data for the client.</returns>
        [AllowAnonymous]
        public async Task<IActionResult> Filter(string? search, int? genreId)
        {
            var query = _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Title.Contains(search));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m => m.MovieGenres.Any(g => g.GenreId == genreId));
            }

            var movies = await query
                .Select(m => new
                {
                    id = m.Id,
                    title = m.Title,
                    releaseYear = m.ReleaseYear,
                    posterUrl = m.PosterUrl,
                    genres = m.MovieGenres.Select(g => g.Genre.Name).ToList(),
                    actors = m.MovieActors.Select(a => a.Actor.Name).ToList()
                })
                .ToListAsync();

            return Json(movies);
        }

        /// <summary>
        /// Displays detailed information for a single movie,
        /// including genres, actors, and reviews.
        /// </summary>
        /// <param name="id">ID of the movie to display.</param>
        /// <returns>View with details for the selected movie.</returns>
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        /// <summary>
        /// Displays a form for creating a new movie.
        /// Populates checkbox lists of all genres and actors.
        /// </summary>
        /// <returns>View with the movie creation form.</returns>
        public IActionResult Create()
        {
            var vm = new MovieFormViewModel
            {
                Movie = new Movie(),
                AllGenres = _context.Genres.ToList(),
                AllActors = _context.Actors.ToList()
            };

            return View(vm);
        }

        /// <summary>
        /// Handles form submission for creating a new movie.
        /// Saves the movie and its selected genres and actors.
        /// </summary>
        /// <param name="vm">View model containing movie data and selected IDs.</param>
        /// <returns>Redirects to Index if successful; otherwise redisplays form.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AllGenres = _context.Genres.ToList();
                vm.AllActors = _context.Actors.ToList();
                return View(vm);
            }

            _context.Movies.Add(vm.Movie);
            await _context.SaveChangesAsync();

            if (vm.SelectedGenreIds != null)
            {
                foreach (var gid in vm.SelectedGenreIds)
                {
                    _context.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = vm.Movie.Id,
                        GenreId = gid
                    });
                }
            }

            if (vm.SelectedActorIds != null)
            {
                foreach (var aid in vm.SelectedActorIds)
                {
                    _context.MovieActors.Add(new MovieActor
                    {
                        MovieId = vm.Movie.Id,
                        ActorId = aid
                    });
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays a form for editing an existing movie.
        /// Loads current genre and actor selections.
        /// </summary>
        /// <param name="id">ID of the movie to edit.</param>
        /// <returns>Edit view if found; NotFound otherwise.</returns>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.MovieGenres)
                .Include(m => m.MovieActors)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            var vm = new MovieFormViewModel
            {
                Movie = movie,
                AllGenres = _context.Genres.ToList(),
                AllActors = _context.Actors.ToList(),
                SelectedGenreIds = movie.MovieGenres.Select(g => g.GenreId).ToList(),
                SelectedActorIds = movie.MovieActors.Select(a => a.ActorId).ToList()
            };

            return View(vm);
        }

        /// <summary>
        /// Handles form submission for editing an existing movie.
        /// Updates the movie and rewrites its genre and actor links.
        /// </summary>
        /// <param name="id">ID of the movie being edited.</param>
        /// <param name="vm">View model with updated movie data.</param>
        /// <returns>Redirects to Index if successful; otherwise redisplays form.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MovieFormViewModel vm)
        {
            if (id != vm.Movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                vm.AllGenres = _context.Genres.ToList();
                vm.AllActors = _context.Actors.ToList();
                return View(vm);
            }

            _context.Movies.Update(vm.Movie);
            await _context.SaveChangesAsync();

            var oldGenres = _context.MovieGenres.Where(mg => mg.MovieId == id);
            _context.MovieGenres.RemoveRange(oldGenres);

            var oldActors = _context.MovieActors.Where(ma => ma.MovieId == id);
            _context.MovieActors.RemoveRange(oldActors);

            if (vm.SelectedGenreIds != null)
            {
                foreach (var gid in vm.SelectedGenreIds)
                {
                    _context.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = id,
                        GenreId = gid
                    });
                }
            }

            if (vm.SelectedActorIds != null)
            {
                foreach (var aid in vm.SelectedActorIds)
                {
                    _context.MovieActors.Add(new MovieActor
                    {
                        MovieId = id,
                        ActorId = aid
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays a confirmation page for deleting a movie.
        /// </summary>
        /// <param name="id">ID of the movie to delete.</param>
        /// <returns>Delete view if found; NotFound otherwise.</returns>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.MovieGenres)
                .Include(m => m.MovieActors)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        /// <summary>
        /// Permanently deletes a movie and its genre and actor relationships.
        /// </summary>
        /// <param name="id">ID of the movie being deleted.</param>
        /// <returns>Redirects to Index after deletion.</returns>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
            {
                var mg = _context.MovieGenres.Where(x => x.MovieId == id);
                var ma = _context.MovieActors.Where(x => x.MovieId == id);

                _context.MovieGenres.RemoveRange(mg);
                _context.MovieActors.RemoveRange(ma);
                _context.Movies.Remove(movie);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Adds a new review for a movie on behalf of the current logged-in user.
        /// </summary>
        /// <param name="movieId">ID of the movie being reviewed.</param>
        /// <param name="rating">Numeric rating value between 1 and 5.</param>
        /// <param name="comment">Optional text comment for the review.</param>
        /// <returns>Redirects to the movie details page after saving.</returns>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddReview(int movieId, int rating, string comment)
        {
            var review = new Review
            {
                MovieId = movieId,
                UserId = User.Identity?.Name ?? "Unknown",
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = movieId });
        }
    }
}
