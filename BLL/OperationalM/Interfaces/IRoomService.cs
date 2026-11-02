using Domain.Enitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.OperationalM.Interfaces
{
    public interface IRoomService
    {
        Room GetRoom(int id);
        List<Room> GetAllRooms();
        Room AddRoom(Room room);
    }
}
