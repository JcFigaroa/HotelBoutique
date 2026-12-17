using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enitites;

namespace DAL.Lodger.Interfaces
{
    public interface IRoomRepository
    {
        Room? GetRoom(int id);
        List<Room> GetAllRooms();
        Room AddRoom(Room room);
    }
}
