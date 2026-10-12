using BLL.Lodger.Interfaces;
using Domain.DTO.Lodger;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Lodger
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CreateBooking(CreateBookingDto dto)
        {
            var result = _service.CreateBooking(dto);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok("Booking created successfully.");
        }
    }
}
