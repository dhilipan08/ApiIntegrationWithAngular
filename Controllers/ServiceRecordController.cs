using APIProject.DTO;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRecordController : ControllerBase
    {
        private readonly ServiceRecordService _serviceRecordService;
        public ServiceRecordController(ServiceRecordService serviceRecordService)
        {
            _serviceRecordService = serviceRecordService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceRecord>>> GetAllServiceRecords()
        {
            return Ok(await _serviceRecordService.Getall());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceRecord>> GetServiceRecordById(int id)
        {
            var record = await _serviceRecordService.GetBy(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpPost]

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceRecord>> CreateServiceRecord(CreateServiceRecordDTO dto)
        {
            var record = new ServiceRecord
            {
                ServiceDate = dto.ServiceDate,
                Cost = dto.Cost,
                Location = dto.Location,
                CarId = dto.CarId
            };
            var created = await _serviceRecordService.Add(record);
            return Ok(created);
        }

        [HttpPut("{id}")]

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceRecord>> UpdateServiceRecord(int id, ServiceRecordDTO dto)
        {
            var record = new ServiceRecord
            {
                ServiceRecordId = dto.ServiceRecordId,
                ServiceDate = dto.ServiceDate,
                Cost = dto.Cost,
                Location = dto.Location,
                CarId = dto.CarId
            };
            var updated = await _serviceRecordService.Put(id, record);
            return Ok(updated);
        }

        [HttpDelete("{id}")]

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteServiceRecord(int id)
        {
            var deleted = await _serviceRecordService.Delete(id);
            return deleted != null ? Ok() : NotFound();
        }
    }
}
