using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GICCinema.Core.Entities;

public class Movie
{
    public string Title { get; set; }
    public int Rows { get; set; }
    public int SeatsPerRow { get; set; }
    public Seat[,] Seats { get; set; }

    public Movie(string title, int rows, int seatsPerRow)
    {
        Title = title;
        Rows = rows;
        SeatsPerRow = seatsPerRow;
        Seats = new Seat[rows, seatsPerRow];

        for (int r = 0; r < rows; r++)
        {
            for (int s = 0; s < seatsPerRow; s++)
            {
                Seats[r, s] = new Seat(r, s);
            }
        }
    }

    public int AvailableSeats =>
        Seats.Cast<Seat>().Count(seat => seat.Status == SeatStatus.Available);
}
