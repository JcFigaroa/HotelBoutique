using DAL.Lodger.Interfaces;
using Domain.Enitites;
using BLL.Lodger.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Lodger.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _repo;

        public RoomService(IRoomRepository repo)
        {
            _repo = repo;
        }

        public Room GetRoom(int id)
        {
            return _repo.GetRoom(id);
        }

        public List<Room> GetAllRooms()
        {
            return _repo.GetAllRooms();
        }

        public Room AddRoom(Room room)
        {
            return _repo.AddRoom(room);
        }
    }
}
