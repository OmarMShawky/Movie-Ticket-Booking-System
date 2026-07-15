using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBooking.Part02;

internal class Projector
{
    public void Start() => Console.WriteLine("Projector started.");
    public void Stop() => Console.WriteLine("Projector stopped.");
}

internal class Ticket
{
    private string _movieName;
    public string MovieName
    {
        get
        {
           return _movieName;
        }
        set
        {
            if(!String.IsNullOrEmpty(value))
                _movieName = value;
        }
    }
    private double _price;
    public double Price
    {
        get
        {
            return _price;
        }
        set
        {
            if (value > 0)
                _price = value;
        }
    }
    public TicketType TicketType { get; set; }
    public Seat Seat { get; set; }

    public double PriceAfterTax => _price * 1.14;

    private static int _ticketCounter = 0;
    public static int TicketCounter => _ticketCounter;

    public int TicketId {  get; private set; }
    public Ticket(string movieName, TicketType type, Seat seat, double price)
    {
        _ticketCounter++;
        TicketId = _ticketCounter;
        MovieName = movieName;
        TicketType = type;
        Seat = seat;
        _price = price;
    }

    public Ticket(string movieName) : this(movieName, TicketType.Standard, new Seat(), 50)
    {

    }

    // Lets StandardTicket / VIPTicket / IMAXTicket construct with (movieName, decimal price)
    public Ticket(string movieName, decimal price)
        : this(movieName, TicketType.Standard, new Seat(), (double)price)
    {
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }

    public static int GetTotalTickets() => _ticketCounter;

    public double CalcTotal(double taxPercent)
    {
        return _price + (_price * taxPercent / 100);
    }
    public double ApplyDiscount(ref double discount)
    {
        if (discount > 0 && discount <= _price)
        {
            _price -= discount;
            discount = 0;
        }
        return _price;
    }

    // 1.a Base version of PrintTicket(). Marked virtual so child classes
    // can override it and add their own ticket-specific fields.
    public virtual void PrintTicket()
    {
        Console.WriteLine($"Ticket ID       : {TicketId}");
        Console.WriteLine($"Movie Name      : {MovieName}");
        Console.WriteLine($"Price           : {Price:F2} EGP");
        Console.WriteLine($"Price After Tax : {PriceAfterTax:F2} EGP");
    }

    // Existing overload (different signature = overloading, not overriding)
    public void PrintTicket(double taxPercent)
    {
        Console.WriteLine($"Movie Name                 : {MovieName}");
        Console.WriteLine($"TicketType                 : {TicketType}");
        Console.WriteLine($"Seat                       : {Seat}");
        Console.WriteLine($"Price                      : {_price}");
        Console.WriteLine($"Total ({taxPercent}% tax   : {CalcTotal(taxPercent)}");
    }

    public void PrintTicketBasic()
    {
        Console.WriteLine($"Movie : {MovieName}");
        Console.WriteLine($"Type  : {TicketType}");
        Console.WriteLine($"Seat  : {Seat}");
        Console.WriteLine($"Price : {_price:F2}");
    }

    // 1.b Two overloaded versions of SetPrice
    public void SetPrice(decimal price)
    {
        if (price > 0)
            Price = (double)price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        if (basePrice > 0 && multiplier > 0)
            Price = (double)(basePrice * multiplier);
    }

    public int GetTotalTicketsSold() => TicketCounter;
}
