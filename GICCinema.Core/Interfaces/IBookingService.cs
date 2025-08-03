using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GICCinema.Core.Entities;

namespace GICCinema.Core.Interfaces;

public interface IBookingService
{
    Booking BookTickets(Movie movie, int ticketCount);
    void ConfirmBooking(Movie movie, Booking booking);
    Booking? GetBooking(string bookingId);
}
