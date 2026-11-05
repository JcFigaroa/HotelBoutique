using Microsoft.AspNetCore.Mvc;
using Domain.Enitites;
using AutoMapper;
using Domain.DTO.OperationalM;
using BLL.OperationalM.Interfaces;

namespace Hotel.Controllers.OperationalM
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;
        private readonly IMapper _mapper;

        public RoomController(IRoomService roomService, IMapper mapper)
        {
            _roomService = roomService;
            _mapper = mapper;
        }

        // GET: api/room
        [HttpGet]
        public IActionResult GetAllRooms()
        {
            var rooms = _roomService.GetAllRooms();
            return Ok(rooms);
        }

        // GET: api/room/5
        [HttpGet("{id}")]
        public IActionResult GetRoom(int id)
        {
            var room = _roomService.GetRoom(id);

            if (room == null)
                return NotFound($"Room with ID {id} not found.");

            return Ok(room);
        }




        // POST: api/room
        [HttpPost]
        public IActionResult AddRoom(RoomDto dto)
        {
            var room = _mapper.Map<Room>(dto);  
            var addedRoom = _roomService.AddRoom(room);
            return CreatedAtAction(nameof(GetRoom), new { id = addedRoom.Id }, addedRoom);
        }
    }
}
