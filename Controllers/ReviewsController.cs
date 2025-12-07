using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSCI3110TermProject.Data;
using CSCI3110TermProject.Models.Entities;
using System.Security.Claims;

namespace CSCI3110TermProject.Controllers
{
    /// <summary>
    /// Handles creation of user reviews for movies.
    /// Requires the user to be logged in before submitting a review.
    /// </summary>
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a form that allows an authenticated user to write a review for a specific movie.
        /// </summary>
        /// <param name="movieId">ID of the movie being reviewed.</param>
        /// <returns>The review creation view.</returns>
        [Authorize]
        public IActionResult Create(int movieId)
        {
            var review = new Review
            {
                MovieId = movieId
            };

            return View(review);
        }

        /// <summary>
        /// Saves a new review to the database.
        /// Automatically attaches the logged-in user's ID and timestamps the review.
        /// </summary>
        /// <param name="review">The review submitted by the user.</param>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(Review review)
        {
            review.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
            review.CreatedAt = DateTime.UtcNow;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Movies", new { id = review.MovieId });
        }
    }
}
