using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBooking.Part02;

class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        SeatNumber = seatNumber;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Seat: {SeatNumber}";
    }

    // 2.a Prints base ticket info + SeatNumber
    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"Seat            : {SeatNumber}");
    }
}
