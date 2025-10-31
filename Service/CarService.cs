using APIProject.Models;
using APIProject.Repository;

namespace APIProject.Service
{
    public class CarService
    {
        private readonly CarRepository _repo;

        public CarService(CarRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Car>> Getall() => _repo.Getall();
        public Task<Car> GetBy(int id) => _repo.GetBy(id);
        public Task<Car> Add(Car car) => _repo.Add(car);
        public Task<Car> Put(int id, Car car) => _repo.Put(id, car);
        public Task<Car> Delete(int id) => _repo.Delete(id);
    }
}
