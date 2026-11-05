using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTO.Lodger;
using Domain.Enitites;

namespace BLL.Lodger.Interfaces
{
    public interface IBookingService
    {
        (bool Success, string Error) CreateBooking(Booking booking);
        //bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut);
        //decimal CalculatePrice(decimal nightlyRate, DateTime checkIn, DateTime checkOut);
        IEnumerable<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut);
    }
}
