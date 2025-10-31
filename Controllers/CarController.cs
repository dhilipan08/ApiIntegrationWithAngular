using APIProject.DTO;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly CarService _carService;
        public CarController(CarService carService)
        {
            _carService = carService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Car>>> GetAllCars()
        {
            return Ok(await _carService.Getall());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetCarById(int id)
        {
            var car = await _carService.GetBy(id);
            if (car == null) return NotFound();
            return Ok(car);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Car>> CreateCar(CreateCarDTO dto)
        {
            var car = new Car
            {
                Make = dto.Make,
                Model = dto.Model,
                Year = dto.Year
            };
            var created = await _carService.Add(car);
            return Ok(created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Car>> UpdateCar(int id, CarDTO dto)
        {
            var car = new Car
            {
                CarId = dto.CarId,
                Make = dto.Make,
                Model = dto.Model,
                Year = dto.Year
            };
            var updated = await _carService.Put(id, car);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteCar(int id)
        {
            var deleted = await _carService.Delete(id);
            return deleted != null ? Ok() : NotFound();
        }
    }
}
