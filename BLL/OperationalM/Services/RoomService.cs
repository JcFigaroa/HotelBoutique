using DAL.Lodger.Interfaces;
using Domain.Enitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.OperationalM.Interfaces;
using BLL.OperationalM.Validations;
using Microsoft.Extensions.Options;

namespace BLL.OperationalM.Services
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
            var room = _repo.GetRoom(id);

            if (room == null)
                throw new KeyNotFoundException($"Room with ID {id} not found.");

            return room;
        }

        public List<Room> GetAllRooms()
        {
            return _repo.GetAllRooms();
        }

        public Room AddRoom(Room room)
        {
            RoomValidation.ValidateRoom(room);
            return _repo.AddRoom(room);
        }
    }
}
