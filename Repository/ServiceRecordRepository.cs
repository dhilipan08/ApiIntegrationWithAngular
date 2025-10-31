using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Repository
{
    public class ServiceRecordRepository : IAutomobile<ServiceRecord, int>
    {
        private readonly AutomobileContext _context;

        public ServiceRecordRepository(AutomobileContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceRecord>> Getall()
        {
            return await _context.ServiceRecords
                .Include(sr => sr.Car)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ServiceRecord> GetBy(int id)
        {
            var record = await _context.ServiceRecords
                .Include(sr => sr.Car)
                .FirstOrDefaultAsync(sr => sr.ServiceRecordId == id);

            if (record == null)
                throw new KeyNotFoundException($"ServiceRecord {id} not found");

            return record;
        }

        public async Task<ServiceRecord> Add(ServiceRecord entity)
        {
            _context.ServiceRecords.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<ServiceRecord> Put(int id, ServiceRecord entity)
        {
            var existing = await _context.ServiceRecords.FindAsync(id)
                ?? throw new KeyNotFoundException($"ServiceRecord {id} not found");
            _context.ServiceRecords.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<ServiceRecord> Delete(int id)
        {
            var record = await _context.ServiceRecords.FindAsync(id)
                ?? throw new KeyNotFoundException($"ServiceRecord {id} not found");

            _context.ServiceRecords.Remove(record);
            await _context.SaveChangesAsync();
            return record;
        }
    }
}
