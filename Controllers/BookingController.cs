using APIProject.DTO;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _bookingService;
        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetAllBookings()
        {
            return Ok(await _bookingService.Getall());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBookingById(int id)
        {
            var booking = await _bookingService.GetBy(id);
            if (booking == null) return NotFound();
            return Ok(booking);
        }

        [HttpPost]

        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<Booking>> CreateBooking(CreateBookingDTO dto)
        {
            var booking = new Booking
            {
                Service = dto.Service,
                Status = dto.Status,
                UserId = dto.UserId,
                CarId = dto.CarId
            };
            var created = await _bookingService.Add(booking);
            return Ok(created);
        }

        [HttpPut("{id}")]

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Booking>> UpdateBooking(int id, BookingDTO dto)
        {
            var booking = new Booking
            {
                BookingId = dto.BookingId,
                Service = dto.Service,
                Status = dto.Status,
                UserId = dto.UserId,
                CarId = dto.CarId
            };
            var updated = await _bookingService.Put(id, booking);
            return Ok(updated);
        }

        [HttpDelete("{id}")]

        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult> DeleteBooking(int id)
        {
            var deleted = await _bookingService.Delete(id);
            return deleted != null ? Ok() : NotFound();
        }
    }
}
