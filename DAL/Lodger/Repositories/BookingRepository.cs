using DAL.DataConnection;
using DAL.Lodger.Interfaces;
using Domain.Enitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Lodger.Repositories
{
    public class BookingRepository : DAL.Lodger.Interfaces.IBookingRepository
    {
        private readonly HotelDbContext _context;

        public BookingRepository(HotelDbContext context)
        {
            _context = context;
        }

        public void AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public List<Booking> GetBookingsForRoom(int roomId)
        {
            return _context.Bookings
                .Where(b => b.RoomId == roomId && b.Status == "Confirmed")
                .ToList();
        }

    }
}
