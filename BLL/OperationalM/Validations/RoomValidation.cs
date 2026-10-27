using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enitites;

namespace BLL.OperationalM.Validations
{
    public static class RoomValidation
    {
        public static void ValidateRoom(Room room)
        {
            if (string.IsNullOrWhiteSpace(room.RoomName))
            {
                throw new ArgumentException("Room name cannot be empty.");
            }
            if (room.Capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            if (room.Capacity > 8)
            {
                throw new ArgumentException("Capacity cannot exceed 8.");
            }
            if (room.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative.");
            }
        }

    }
}
