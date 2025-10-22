using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.Data;
using MultiMart2.DTO;
using MultiMart2.Model;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public ReviewController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        // POST: api/Review
        [HttpPost]
        public IActionResult AddReview([FromBody] ReviewDTO reviewDto)
        {
            if (reviewDto == null) return BadRequest("Invalid review data");

            var review = new Review
            {
                UserId = reviewDto.UserId,
                ProductId = reviewDto.ProductId,
                Rating = reviewDto.Rating,
                Comment = reviewDto.Comment,
                ReviewDate = DateTime.UtcNow
            };

            dbContext.Review.Add(review);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetReviewById), new { id = review.ReviewId }, review);
        }

        // GET: api/Review
        [HttpGet]
        public IActionResult GetAllReviews()
        {
            var reviews = dbContext.Review
                .Include(r => r.User)
                .Include(r => r.Product)
                .ToList();

            return Ok(reviews);
        }

        // GET: api/Review/{id}
        [HttpGet("{id}")]
        public IActionResult GetReviewById(int id)
        {
            var review = dbContext.Review
                .Include(r => r.User)
                .Include(r => r.Product)
                .FirstOrDefault(r => r.ReviewId == id);

            if (review == null) return NotFound("Review not found");

            return Ok(review);
        }

        // PUT: api/Review/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateReview(int id, [FromBody] ReviewDTO reviewDto)
        {
            if (reviewDto == null) return BadRequest("Invalid review data");

            var review = dbContext.Review.Find(id);
            if (review == null) return NotFound("Review not found");

            review.Rating = reviewDto.Rating;
            review.Comment = reviewDto.Comment;
            review.ReviewDate = DateTime.UtcNow; // Update timestamp if needed

            dbContext.SaveChanges();
            return Ok(review);
        }

        // DELETE: api/Review/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteReview(int id)
        {
            var review = dbContext.Review.Find(id);
            if (review == null) return NotFound("Review not found");

            dbContext.Review.Remove(review);
            dbContext.SaveChanges();
            return Ok("Review deleted successfully");
        }
    }
}
