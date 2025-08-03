using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GICCinema.Core.Entities;

public class Seat
{
    public int Row { get; set; }
    public int Col { get; set; }
    public SeatStatus Status { get; set; } = SeatStatus.Available;

    public string BookingId { get; set; }

    public Seat(int row, int col)
    {
        Row = row;
        Col = col;
    }
}

public enum SeatStatus
{
    Available,
    Reserved
}
