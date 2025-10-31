using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Repository
{
    public class CarRepository : IAutomobile<Car, int>
    {
        private readonly AutomobileContext _context;

        public CarRepository(AutomobileContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> Getall()
        {
            return await _context.Cars
                .Include(c => c.Booking)
                .Include(c => c.ServiceRecord)
                .Include(c => c.Reviews)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Car> GetBy(int id)
        {
            var car = await _context.Cars
                .Include(c => c.Booking)
                .Include(c => c.ServiceRecord)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (car == null)
                throw new KeyNotFoundException($"Car {id} not found");

            return car;
        }

        public async Task<Car> Add(Car entity)
        {
            _context.Cars.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Car> Put(int id, Car entity)
        {
            var existing = await _context.Cars.FirstOrDefaultAsync(a=>a.CarId == id)
                ?? throw new KeyNotFoundException($"Car {id} not found");

            _context.Cars.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Car> Delete(int id)
        {
            var car = await _context.Cars.FirstOrDefaultAsync(a => a.CarId == id)
                ?? throw new KeyNotFoundException($"Car {id} not found");

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
            return car;
        }
    }
}
