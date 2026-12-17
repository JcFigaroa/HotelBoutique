//using BLL.Lodger.Services;
//using DAL.Lodger.Interfaces;
//using Domain.DTO.OperationalM;
//using Domain.Enitites;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace NUnitTestProject
//{
//    public class BookingServiceTest
//    {
//        private Mock<IBookingRepository> _bookingRepositoryMock;
//        private Mock<IRoomRepository> _roomRepositoryMock;
//        private BookingService _bookingService;



//        [SetUp]
//        public void Setup()
//        {
//            _bookingRepositoryMock = new Mock<IBookingRepository>();
//            _roomRepositoryMock = new Mock<IRoomRepository>();

//            _bookingService = new BookingService(_bookingRepositoryMock.Object,_roomRepositoryMock.Object);
//        }


//        //[Test]
//        //public void CreateBooking_RoomDoesNotExist_returnFailure()
//        //{


//        //    // Arrange
//        //    Room room = false;

//        //    var booking = new Booking
//        //    {
//        //        RoomId = 4,
//        //        CheckIn = new DateTime(2026, 1, 13),
//        //        CheckOut = new DateTime(2026, 1, 18)
//        //    };

//        //    _roomRepositoryMock.Setup(repo => repo.GetRoom(4)).Returns(room);

//        //    // Act
//        //    var result = _bookingService.CreateBooking(booking);

//        //    // Assert
//        //    Assert.Multiple(() =>
//        //    {
//        //        Assert.That(result.Success, Is.False);
//        //        Assert.That(result.Error, Is.EqualTo(
//        //            "Room not found."));
//        //    });
//        //}

//        [Test]
//        public void CreateBooking_RoomIsNotAvailable_returnFailure()
//        {
//            Booking booking = new Booking
//            {
//                RoomId = 4,
//                CheckIn = new DateTime(2026, 04, 16),
//                CheckOut = new DateTime(2026, 04, 20)
//            };

//            // Arrange
//            var ExistingBooking = new Booking
//            {
//                RoomId = 4,
//                CheckIn = new DateTime(2026, 04, 17),
//                CheckOut = new DateTime(2026,04, 19)
//            };

//            _bookingRepositoryMock.Setup(r => r.GetBookingsForRoom(4)).Returns(new List<Booking>{ExistingBooking});

//            // Setup
//            var result = _bookingService.IsRoomAvailable(booking.RoomId, booking.CheckIn, booking.CheckOut);


//            // Assert
//            Assert.That(result, Is.False);
//        }

//        [Test]
//        public void CreateBooking_CheckInBeforeCheckout_returnFailure()
//        {
//            // Arrange
//            Booking booking = new Booking
//            {
//                RoomId = 1,
//                CheckIn = new DateTime(2026, 12, 12),
//                CheckOut = new DateTime(2026, 11, 11)
//            };

//            // Room must exist
//            _roomRepositoryMock
//                .Setup(r => r.GetRoom(1))
//                .Returns(new Room
//                {
//                    Id = 1,
//                    Price = 100
//                });

//            // Room must be available
//            _bookingRepositoryMock
//                .Setup(r => r.GetBookingsForRoom(1))
//                .Returns(new List<Booking>());

//            // Setup 
//            var result = _bookingService.CreateBooking(booking);

//            // Assert
//            Assert.Multiple(() =>
//            {
//                Assert.That(result.Success, Is.False);
//                Assert.That(result.Error, Is.EqualTo(
//                    "Check-out must be after check-in."));
//            });

//        }

//        [Test]
//        public void CalculatePrice_ThreeNights_ReturnsNightlyRatePlusCleaningFee()
//        {
//            var checkIn = new DateTime(2026, 1, 10);
//            var checkOut = new DateTime(2026, 1, 13);

//            var result = _bookingService.CalculatePrice(
//                nightlyRate: 100m,
//                checkIn,
//                checkOut);

//            Assert.That(result, Is.EqualTo(355m));
//        }


//    }
//}
