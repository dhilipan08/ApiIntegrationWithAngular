using APIProject.Models;
using APIProject.Repository;

namespace APIProject.Service
{
    public class BookingService
    {
        private readonly BookingRepository _repo;

        public BookingService(BookingRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Booking>> Getall() => _repo.Getall();
        public Task<Booking> GetBy(int id) => _repo.GetBy(id);
        public Task<Booking> Add(Booking booking) => _repo.Add(booking);
        public Task<Booking> Put(int id, Booking booking) => _repo.Put(id, booking);
        public Task<Booking> Delete(int id) => _repo.Delete(id);
    }
}
