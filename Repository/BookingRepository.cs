using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Repository
{
    public class BookingRepository : IAutomobile<Booking, int>
    {
        private readonly AutomobileContext _context;

        public BookingRepository(AutomobileContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> Getall()
        {
            return await _context.Bookings
                .Include(b => b.Car)
                .Include(b => b.User)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Booking> GetBy(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Car)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                throw new KeyNotFoundException($"Booking {id} not found");

            return booking;
        }

        public async Task<Booking> Add(Booking entity)
        {
            _context.Bookings.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Booking> Put(int id, Booking entity)
        {
            var existing = await _context.Bookings.FindAsync(id)
                ?? throw new KeyNotFoundException($"Booking {id} not found");

            _context.Bookings.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Booking> Delete(int id)
        {
            var booking = await _context.Bookings.FindAsync(id)
                ?? throw new KeyNotFoundException($"Booking {id} not found");

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return booking;
        }
    }
}
