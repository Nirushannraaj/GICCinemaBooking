using NUnit.Framework;
using GICCinema.Core.Entities;
using GICCinema.Application.Services;

namespace GICCinemaBooking.Tests
{

    [TestFixture]
    public class BookingServiceTests
    {
        private Movie _movie;
        private BookingService _bookingService;

        [SetUp]
        public void Setup()
        {
            _movie = new Movie("Sample Movie", 3, 5); // 3 rows, 5 seats each
            _bookingService = new BookingService();
        }

        [Test]
        public void BookTickets_ShouldReturnBooking_WithCorrectSeatCount()
        {
            var booking = _bookingService.BookTickets(_movie, 3);
            Assert.NotNull(booking);
            Assert.AreEqual(3, booking.Seats.Count);
        }

        [Test]
        public void BookTickets_ShouldThrow_WhenNotEnoughSeats()
        {
            var booking1 = _bookingService.BookTickets(_movie, 15);
            Assert.Throws<InvalidOperationException>(() => _bookingService.BookTickets(_movie, 1));
        }

        [Test]
        public void ConfirmBooking_ShouldUpdateSeatStatus()
        {
            var booking = _bookingService.BookTickets(_movie, 2);
            _bookingService.ConfirmBooking(_movie, booking);

            foreach (var seat in booking.Seats)
            {
                Assert.AreEqual(SeatStatus.Reserved, seat.Status);
            }
        }

        [Test]
        public void GetBooking_ShouldReturnCorrectBooking()
        {
            var booking = _bookingService.BookTickets(_movie, 2);
            var fetched = _bookingService.GetBooking(booking.Id);
            Assert.NotNull(fetched);
            Assert.AreEqual(booking.Id, fetched.Id);
        }

        [Test]
        public void GetBooking_ShouldReturnNull_WhenBookingNotFound()
        {
            var fetched = _bookingService.GetBooking("INVALID");
            Assert.IsNull(fetched);
        }
    }
}