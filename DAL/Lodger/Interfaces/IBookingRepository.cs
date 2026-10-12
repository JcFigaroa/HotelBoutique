using Domain.Enitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Lodger.Interfaces
{
    public interface IBookingRepository
    {
        void AddBooking(Booking booking);
        List<Booking> GetBookingsForRoom(int roomId);
    }
}
