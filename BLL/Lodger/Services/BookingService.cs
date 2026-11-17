using DAL.Lodger.Interfaces;
using Domain.Enitites;
using Domain.DTO.OperationalM;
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

        public (bool Success, string? Error) CreateBooking(Booking booking)
        {

            var room = _roomRepo.GetRoom(booking.RoomId);

            //if (room == null)
            //    return (false, "Room not found.");

            if (!IsRoomAvailable(booking.RoomId, booking.CheckIn, booking.CheckOut))
                return (false, "Room is not available.");

            if (booking.CheckIn >= booking.CheckOut)
                return (false, "Check-out must be after check-in.");



            booking.TotalPrice = CalculatePrice(room.Price, booking.CheckIn, booking.CheckOut);

            _bookingRepo.AddBooking(booking);
            string booking_confirmation_message = "Booking confirmed";

            return (true, booking_confirmation_message);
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
            
            return nightlyRate * nights + 55; // 55euro for cleaning fee
        }

        public IEnumerable<AvailableRoomDto> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            if (checkIn >= checkOut)
                throw new ArgumentException(
                    "Check-out date must be after check-in date.");

            var allRooms = _roomRepo.GetAllRooms();

            var availableRooms = new List<AvailableRoomDto>();

            foreach (var room in allRooms)
            {
                if (IsRoomAvailable(room.Id, checkIn, checkOut))
                {
                    availableRooms.Add(new AvailableRoomDto{
                        Id = room.Id,RoomName = room.RoomName,Capacity = room.Capacity, PricePerNight = room.Price,TotalPrice = CalculatePrice(room.Price,checkIn,checkOut)
                    });
                }
            }
            return availableRooms;
        }

        //Testing git branch 
    }
}
