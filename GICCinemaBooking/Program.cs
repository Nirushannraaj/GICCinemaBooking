using GICCinema.Core.Entities;
using GICCinema.Application.Services;
using GICCinema.Infrastructure.Logging;

var logger = new ConsoleLoggerService();

try
{
    Console.WriteLine("Please define movie title and seating map in [Title] [Row] [SeatsPerRow] format:");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        throw new ArgumentException("Movie input cannot be empty.");

    var parts = input.Split(" ");
    var movieTitle = parts[0];
    var rows = int.Parse(parts[1]);
    var seatsPerRow = int.Parse(parts[2]);

    if (rows > 26 || seatsPerRow > 50)
        throw new ArgumentException("Rows max 26, SeatsPerRow max 50.");

    var movie = new Movie(movieTitle, rows, seatsPerRow);

    var bookingService = new BookingService();

    while (true)
    {
        Console.WriteLine($"\nWelcome to GIC Cinemas");
        Console.WriteLine($"[1] Book tickets for {movie.Title} ({movie.AvailableSeats} seats available)");
        Console.WriteLine("[2] Check bookings");
        Console.WriteLine("[3] Exit");
        Console.Write("Please enter your selection: ");
        var choice = Console.ReadLine();

        if (choice == "1")
        {
            while (true)
            {
                Console.WriteLine("\nEnter number of tickets to book, or enter blank to go back to main menu:");
                var ticketInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ticketInput))
                    break;

                if (!int.TryParse(ticketInput, out var ticketCount))
                {
                    logger.LogError("Invalid ticket number");
                    continue;
                }

                if (ticketCount > movie.AvailableSeats)
                {
                    logger.LogError($"Sorry, only {movie.AvailableSeats} seats available.");
                    continue;
                }

                Booking booking;
                try
                {
                    booking = bookingService.BookTickets(movie, ticketCount);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex.Message);
                    continue;
                }

                DisplaySeatingMap(movie, booking);

                while (true)
                {
                    Console.WriteLine("Enter blank to accept seat selection, or enter new seating position (e.g. B03):");
                    var newPos = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newPos))
                    {
                        bookingService.ConfirmBooking(movie, booking);
                        logger.LogInfo($"Booking id {booking.Id} confirmed.");
                        break;
                    }
                    else
                    {
                        if (TryReallocate(movie, booking, newPos))
                        {
                            DisplaySeatingMap(movie, booking);
                        }
                        else
                        {
                            logger.LogError("Invalid seat selection.");
                        }
                    }
                }
                break;
            }
        }
        else if (choice == "2")
        {
            while (true)
            {
                Console.WriteLine("Enter booking id, or enter blank to go back to main menu:");
                var bookingId = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(bookingId))
                    break;

                var booking = bookingService.GetBooking(bookingId);
                if (booking == null)
                {
                    logger.LogError("Booking not found.");
                    continue;
                }
                DisplaySeatingMap(movie, booking);
            }
        }
        else if (choice == "3")
        {
            Console.WriteLine("Thank you for using GIC Cinemas system. Bye!");
            break;
        }
    }
}
catch (Exception ex)
{
    logger.LogError(ex.Message);
}

static void DisplaySeatingMap(Movie movie, Booking booking)
{
    Console.WriteLine("\n          S C R E E N");
    Console.WriteLine(new string('-', movie.SeatsPerRow * 2 + 5));

    for (int r = movie.Rows - 1; r >= 0; r--)
    {
        char rowLabel = (char)('A' + r);
        Console.Write($"{rowLabel} ");
        for (int s = 0; s < movie.SeatsPerRow; s++)
        {
            var seat = movie.Seats[r, s];
            if (seat.Status == SeatStatus.Available)
                Console.Write(". ");
            else if (seat.BookingId == booking.Id)
                Console.Write("o ");
            else
                Console.Write("# ");
        }
        Console.WriteLine();
    }

    Console.Write("  ");
    for (int s = 1; s <= movie.SeatsPerRow; s++)
        Console.Write($"{s} ");
    Console.WriteLine();
}

static bool TryReallocate(Movie movie, Booking booking, string pos)
{
    try
    {
        var rowChar = pos[0];
        var row = rowChar - 'A';
        var col = int.Parse(pos.Substring(1)) - 1;

        if (row < 0 || row >= movie.Rows || col < 0 || col >= movie.SeatsPerRow)
            return false;

        int needed = booking.Seats.Count;

        // clear old
        foreach (var seat in booking.Seats)
        {
            seat.Status = SeatStatus.Available;
            seat.BookingId = null;
        }

        booking.Seats.Clear();

        int allocated = 0;

        for (int s = col; s < movie.SeatsPerRow && allocated < needed; s++)
        {
            if (movie.Seats[row, s].Status == SeatStatus.Available)
            {
                movie.Seats[row, s].Status = SeatStatus.Reserved;
                movie.Seats[row, s].BookingId = booking.Id;
                booking.Seats.Add(movie.Seats[row, s]);
                allocated++;
            }
        }

        // overflow
        if (allocated < needed)
        {
            for (int r = row - 1; r >= 0 && allocated < needed; r--)
            {
                for (int s = 0; s < movie.SeatsPerRow && allocated < needed; s++)
                {
                    if (movie.Seats[r, s].Status == SeatStatus.Available)
                    {
                        movie.Seats[r, s].Status = SeatStatus.Reserved;
                        movie.Seats[r, s].BookingId = booking.Id;
                        booking.Seats.Add(movie.Seats[r, s]);
                        allocated++;
                    }
                }
            }
        }

        return allocated == needed;
    }
    catch
    {
        return false;
    }
}
