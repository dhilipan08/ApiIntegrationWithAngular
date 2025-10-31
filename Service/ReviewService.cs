using APIProject.Models;
using APIProject.Repository;

namespace APIProject.Service
{
    public class ReviewService
    {
        private readonly ReviewRepository _repo;

        public ReviewService(ReviewRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Review>> Getall() => _repo.Getall();
        public Task<Review> GetBy(int id) => _repo.GetBy(id);
        public Task<Review> Add(Review review) => _repo.Add(review);
        public Task<Review> Put(int id, Review review) => _repo.Put(id, review);
        public Task<Review> Delete(int id) => _repo.Delete(id);
    }
}
