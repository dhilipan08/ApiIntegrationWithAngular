using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Repository
{
    public class ReviewRepository : IAutomobile<Review, int>
    {
        private readonly AutomobileContext _context;

        public ReviewRepository(AutomobileContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> Getall()
        {
            return await _context.Reviews
                .Include(r => r.Car)
                .Include(r => r.User)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Review> GetBy(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.Car)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReviewId == id);

            if (review == null)
                throw new KeyNotFoundException($"Review {id} not found");

            return review;
        }

        public async Task<Review> Add(Review entity)
        {
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Review> Put(int id, Review entity)
        {
            var existing = await _context.Reviews.FindAsync(id)
                ?? throw new KeyNotFoundException($"Review {id} not found");
            _context.Reviews.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Review> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id)
                ?? throw new KeyNotFoundException($"Review {id} not found");

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return review;
        }
    }
}
