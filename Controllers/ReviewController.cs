using APIProject.DTO;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;
        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Review>>> GetAllReviews()
        {
            return Ok(await _reviewService.Getall());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Review>> GetReviewById(int id)
        {

            var review = await _reviewService.GetBy(id);
            if (review == null) return NotFound();
            return Ok(review);
        }

        [HttpPost]

        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<Review>> CreateReview(CreateReviewDTO dto)
        {
            var review = new Review
            {
                Rating = dto.Rating,
                Comments = dto.Comments,
                UserId = dto.UserId,
                CarId = dto.CarId
            };
            var created = await _reviewService.Add(review);
            return Ok(created);
        }

        [HttpPut("{id}")]

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Review>> UpdateReview(int id, ReviewDTO dto)
        {
            var review = new Review
            {
                ReviewId = dto.ReviewId,
                Rating = dto.Rating,
                Comments = dto.Comments,
                UserId = dto.UserId,
                CarId = dto.CarId
            };
            var updated = await _reviewService.Put(id, review);
            return Ok(updated);
        }

        [HttpDelete("{id}")]

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteReview(int id)
        {
            var deleted = await _reviewService.Delete(id);
            return deleted != null ? Ok() : NotFound();
        }
    }
}
