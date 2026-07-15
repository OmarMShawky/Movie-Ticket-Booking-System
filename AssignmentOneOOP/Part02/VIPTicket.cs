using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBooking.Part02;

class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; private set; } = 50;

    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price)
    {
        LoungeAccess = loungeAccess;
        TicketType = TicketType.VIP;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
    }

    // 2.b Prints base ticket info + LoungeAccess + ServiceFee
    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"Lounge Access   : {(LoungeAccess ? "Yes" : "No")}");
        Console.WriteLine($"Service Fee     : {ServiceFee} EGP");
    }
}
