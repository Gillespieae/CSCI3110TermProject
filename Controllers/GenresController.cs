using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSCI3110TermProject.Data;
using CSCI3110TermProject.Models.Entities;

namespace CSCI3110TermProject.Controllers
{
    /// <summary>
    /// Handles CRUD operations for Genre entities.
    /// Genres can be assigned to Movies through MovieGenres.
    /// </summary>
    [Authorize]
    public class GenresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GenresController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a list of all genres.
        /// </summary>
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Genres.ToListAsync());
        }

        /// <summary>
        /// Shows the form to create a new genre.
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Handles creation of a genre.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Loads genre for editing.
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        /// <summary>
        /// Handles updating genre information.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Genre genre)
        {
            if (id != genre.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(genre);

            _context.Genres.Update(genre);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Shows delete confirmation.
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Id == id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        /// <summary>
        /// Deletes a genre and removes all MovieGenre connections.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var genre = await _context.Genres.FindAsync(id);

            if (genre != null)
            {
                var links = _context.MovieGenres.Where(x => x.GenreId == id);
                _context.MovieGenres.RemoveRange(links);

                _context.Genres.Remove(genre);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
