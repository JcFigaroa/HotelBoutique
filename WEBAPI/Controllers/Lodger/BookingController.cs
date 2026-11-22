using BLL.Lodger.Interfaces;
using Domain.DTO.Lodger;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Domain.Enitites;

namespace Hotel.Controllers.Lodger
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;
        private readonly IMapper _mapper;

        public BookingController(IBookingService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        public IActionResult CreateBooking(CreateBookingDto dto)
        {
            var booking = _mapper.Map<Booking>(dto);
            var result = _service.CreateBooking(booking);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok("Booking created successfully.");
        }


        //// Available rooms endpoint
        //[HttpGet("available-rooms")]
        //public IActionResult GetAvailableRooms([FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
        //{
        //    try
        //    {
        //        var rooms = _service.GetAvailableRooms(
        //            checkIn,
        //            checkOut);

        //        return Ok(rooms);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
    }
}
