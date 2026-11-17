using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTO.OperationalM;
using Domain.Enitites;


namespace BLL.Lodger.Interfaces
{
    public interface IBookingService
    {
        (bool Success, string Error) CreateBooking(Booking booking);
        IEnumerable<AvailableRoomDto> GetAvailableRooms(DateTime checkIn, DateTime checkOut);
    }
}
