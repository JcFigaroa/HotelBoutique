using BLL.Lodger.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Domain.Enitites;

namespace Hotel.Controllers.Lodger
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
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
        public IActionResult AddRoom([FromBody] Room room)
        {
            var addedRoom = _roomService.AddRoom(room);
            return CreatedAtAction(nameof(GetRoom), new { id = addedRoom.Id }, addedRoom);
        }
    }
}
