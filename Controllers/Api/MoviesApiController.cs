using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSCI3110TermProject.Data;

namespace CSCI3110TermProject.Controllers.Api
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MoviesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var movies = await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .ToListAsync();

            return Ok(movies);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string? query)
        {
            var results = await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Where(m => string.IsNullOrWhiteSpace(query) || m.Title.Contains(query))
                .ToListAsync();

            return Ok(results);
        }

        [HttpGet("byGenre/{genreId}")]
        public async Task<IActionResult> GetByGenre(int genreId)
        {
            var results = await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Where(m => m.MovieGenres.Any(g => g.GenreId == genreId))
                .ToListAsync();

            return Ok(results);
        }
    }
}
