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

        public (bool Success, string Error) CreateBooking(CreateBookingDto dto)
        {
            if (dto.CheckIn >= dto.CheckOut)
                return (false, "Check-out must be after check-in.");

            if (!IsRoomAvailable(dto.RoomId, dto.CheckIn, dto.CheckOut))
                return (false, "Room is not available.");

            var room = _roomRepo.GetRoom(dto.RoomId);

            var booking = new Booking
            {
                RoomId = dto.RoomId,
                UserId = dto.UserId,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                TotalPrice = CalculatePrice(room.Price, dto.CheckIn, dto.CheckOut)
            };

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

        private decimal CalculatePrice(decimal nightlyRate, DateTime checkIn, DateTime checkOut)
        {
            var nights = (checkOut - checkIn).Days;
            return nightlyRate * nights;
        }
    }
}
