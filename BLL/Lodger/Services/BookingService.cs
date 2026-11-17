using DAL.Lodger.Interfaces;
using Domain.Enitites;
using Domain.DTO.Lodger;
using BLL.Lodger.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Lodger.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IRoomRepository _roomRepo;

        public BookingService(IBookingRepository bookingRepo, IRoomRepository roomRepo)
        {
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
        }

        public (bool Success, string Error) CreateBooking(Booking booking)
        {
            if (booking.CheckIn >= booking.CheckOut)
                return (false, "Check-out must be after check-in.");

            if (!IsRoomAvailable(booking.RoomId, booking.CheckIn, booking.CheckOut))
                return (false, "Room is not available.");

            var room = _roomRepo.GetRoom(booking.RoomId);


            _bookingRepo.AddBooking(booking);

            return (true, null);
        }

        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var bookings = _bookingRepo.GetBookingsForRoom(roomId);

            return !bookings.Any(b =>
                b.CheckIn < checkOut &&
                b.CheckOut > checkIn
            );
        }

        public decimal CalculatePrice(decimal nightlyRate, DateTime checkIn, DateTime checkOut)
        {

            var nights = (checkOut - checkIn).Days;
            return nightlyRate * nights;
        }

        //Testing git branch 
    }
}
