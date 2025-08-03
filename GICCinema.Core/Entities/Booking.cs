using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GICCinema.Core.Entities;

public class Booking
{
    public string Id { get; set; }
    public List<Seat> Seats { get; set; } = new();

    public Booking(string id)
    {
        Id = id;
    }
}

