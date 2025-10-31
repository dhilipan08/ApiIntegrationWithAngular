using APIProject.Models;
using APIProject.Repository;

namespace APIProject.Service
{
    public class ServiceRecordService
    {
        private readonly ServiceRecordRepository _repo;

        public ServiceRecordService(ServiceRecordRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<ServiceRecord>> Getall() => _repo.Getall();
        public Task<ServiceRecord> GetBy(int id) => _repo.GetBy(id);
        public Task<ServiceRecord> Add(ServiceRecord record) => _repo.Add(record);
        public Task<ServiceRecord> Put(int id, ServiceRecord record) => _repo.Put(id, record);
        public Task<ServiceRecord> Delete(int id) => _repo.Delete(id);
    }
}
