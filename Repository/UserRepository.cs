using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Repository
{
    public class UserRepository : IAutomobile<User, int>
    {
        private readonly AutomobileContext _context;

        public UserRepository(AutomobileContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> Getall()
        {
            return await _context.Users
                .Include(u => u.Bookings)
                .Include(u => u.Reviews)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<User> GetBy(int id)
        {
            var user = await _context.Users
                .Include(u => u.Bookings)
                .Include(u => u.Reviews)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
                throw new KeyNotFoundException($"User {id} not found");

            return user;
        }

        public async Task<User> Add(User entity)
        {
            _context.Users.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<User> Put(int id, User entity)
        {
            var existing = await _context.Users.FindAsync(id)
                ?? throw new KeyNotFoundException($"User {id} not found");
            _context.Users.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<User> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id)
                ?? throw new KeyNotFoundException($"User {id} not found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
