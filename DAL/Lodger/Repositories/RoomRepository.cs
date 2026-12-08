using DAL.DataConnection;
using Domain.Enitites;
using DAL.Lodger.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Lodger.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly HotelDbContext _context;

        public RoomRepository(HotelDbContext context)
        {
            _context = context;
        }

        // Need to understand why is this green.
        //public Room GetRoom(int id)
        //{
        //    var room = _context.Rooms
        //        .FirstOrDefault(r => r.Id == id);

        //    if (room == null)
        //        throw new KeyNotFoundException($"Room {id} was not found.");

        //    return room;
        //}

        public Room? GetRoom(int id)
        {
            return _context.Rooms.FirstOrDefault(r => r.Id == id);
        }

        public List<Room> GetAllRooms()
        {
            return _context.Rooms.ToList();
        }

        public Room AddRoom(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
            return room;
        }
    }
}
