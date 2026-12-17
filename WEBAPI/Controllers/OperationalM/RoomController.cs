using Microsoft.AspNetCore.Mvc;
using Domain.Enitites;
using AutoMapper;
using Domain.DTO.OperationalM;
using BLL.OperationalM.Interfaces;
using BLL.Lodger.Services;
using BLL.Lodger.Interfaces;

namespace Hotel.Controllers.OperationalM
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;
        private readonly IMapper _mapper;
        private readonly IBookingService _bookingService;

        public RoomController(IRoomService roomService, IMapper mapper, IBookingService bookingService)
        {
            _roomService = roomService;
            _mapper = mapper;
            _bookingService = bookingService;
        }



        // GET: api/room/5
        [HttpGet("{id}")]
        public IActionResult GetRoom(int id)
        {
            try
            {
                return Ok(_roomService.GetRoom(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }



        // POST: api/room
        [HttpPost]
        public IActionResult AddRoom(RoomDto dto)
        {
            var room = _mapper.Map<Room>(dto);  
            var addedRoom = _roomService.AddRoom(room);
            return CreatedAtAction(nameof(GetRoom), new { id = addedRoom.Id }, addedRoom);
        }


        [HttpGet]
        public IActionResult GetRooms([FromQuery] DateTime? checkIn, [FromQuery] DateTime? checkOut)
        {
            
            if (checkIn is null && checkOut is null)
            {
                var allRooms = _roomService.GetAllRooms();      //  gets the data
                return Ok(allRooms);                            //  sends it back (200 OK)
            }

            // Only one date given: error
            if (checkIn is null || checkOut is null)
            {
                return BadRequest("Provide both checkIn and checkOut.");
            }

            // Both dates given: return only available rooms
            try
            {
                var availableRooms = _bookingService.GetAvailableRooms(checkIn.Value, checkOut.Value); 
                return Ok(availableRooms);                                                             
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
