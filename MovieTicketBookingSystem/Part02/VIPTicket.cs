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

    // Supplies VIPTicket's specific detail for the unified PrintTicket().
    protected override string GetSpecificDetails() =>
        $"Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee:0.##}";
}
