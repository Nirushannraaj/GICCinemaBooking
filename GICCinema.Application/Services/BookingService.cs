using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GICCinema.Core.Entities;
using GICCinema.Core.Interfaces;

namespace GICCinema.Application.Services;

public class BookingService : IBookingService
{
    private readonly Dictionary<string, Booking> _bookings = new();
    private int _bookingCounter = 1;

    public Booking BookTickets(Movie movie, int ticketCount)
    {
        if (ticketCount > movie.AvailableSeats)
            throw new InvalidOperationException($"Only {movie.AvailableSeats} seats available.");

        var bookingId = $"GIC{_bookingCounter.ToString("D4")}";
        _bookingCounter++;

        var booking = new Booking(bookingId);

        // Allocate seats default: from furthest back, middle-most
        var rows = movie.Rows;
        var seatsPerRow = movie.SeatsPerRow;
        int allocated = 0;

        for (int row = rows - 1; row >= 0 && allocated < ticketCount; row--)
        {
            int middle = seatsPerRow / 2 - ticketCount / 2;
            for (int seat = middle; seat < seatsPerRow && allocated < ticketCount; seat++)
            {
                if (movie.Seats[row, seat].Status == SeatStatus.Available)
                {
                    movie.Seats[row, seat].Status = SeatStatus.Reserved;
                    movie.Seats[row, seat].BookingId = booking.Id;
                    booking.Seats.Add(movie.Seats[row, seat]);
                    allocated++;
                }
            }
        }

        _bookings.Add(booking.Id, booking);

        return booking;
    }

    public void ConfirmBooking(Movie movie, Booking booking)
    {
        foreach (var seat in booking.Seats)
        {
            seat.Status = SeatStatus.Reserved;
        }
    }

    public Booking? GetBooking(string bookingId)
    {
        if (_bookings.ContainsKey(bookingId))
            return _bookings[bookingId];

        return null;
    }
}

